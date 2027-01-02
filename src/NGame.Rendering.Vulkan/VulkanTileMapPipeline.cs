using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Rendering;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Graphics;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan;



internal sealed class VulkanTileMapPipeline : IDisposable
{
	private const int InitialCapacity = 64;
	private const int InitialTileCapacity = 256;
	private const int PipelineIndex = 1;

	private readonly VulkanGraphicsContext _context;
	private readonly VulkanTextureRegistry _textures;
	private readonly int _frameCount;
	private readonly DescriptorSetLayout _setLayout;
	private readonly PipelineLayout _pipelineLayout;
	private readonly Pipeline _pipeline;
	private readonly DescriptorPool _descriptorPool;
	private readonly FrameSlot[] _frames;

	private readonly List<TileMapPayload> _payloads = [];
	private PreparedTileMap[] _prepared = new PreparedTileMap[InitialCapacity];
	private int[] _preparedSlotByPayload = new int[InitialCapacity];
	private VulkanGpuTile[] _tiles = new VulkanGpuTile[InitialTileCapacity];
	private int _tileCount;
	private int _capacity = InitialCapacity;
	private bool _disposed;


	public VulkanTileMapPipeline(
		VulkanGraphicsContext context,
		RenderPass renderPass,
		VulkanTextureRegistry textures,
		int frameCount
	)
	{
		_context = context;
		_textures = textures;
		_frameCount = frameCount;

		_setLayout = VulkanDescriptorHelper.CreateLayout(
			context.Vk,
			context.Device,
			new DescriptorSetLayoutBinding
			{
				Binding = 0,
				DescriptorType = DescriptorType.UniformBuffer,
				DescriptorCount = 1,
				StageFlags = ShaderStageFlags.VertexBit
			},
			new DescriptorSetLayoutBinding
			{
				Binding = 1,
				DescriptorType = DescriptorType.StorageBuffer,
				DescriptorCount = 1,
				StageFlags = ShaderStageFlags.VertexBit
			}
		);

		_pipelineLayout = VulkanGraphicsPipelineHelper.CreatePipelineLayout(
			context,
			[_setLayout, textures.TextureDescriptorSetLayout],
			[
				new PushConstantRange
				{
					StageFlags = ShaderStageFlags.VertexBit,
					Offset = 0,
					Size = (uint)Marshal.SizeOf<VulkanTilePushConstants>()
				}
			]
		);

		_pipeline = VulkanGraphicsPipelineHelper.CreatePipeline(
			context,
			renderPass,
			_pipelineLayout,
			"tilemap.vert.spv",
			"tilemap.frag.spv",
			PrimitiveTopology.TriangleStrip
		);

		_descriptorPool = VulkanDescriptorHelper.CreatePool(
			context.Vk,
			context.Device,
			(uint)frameCount,
			new DescriptorPoolSize
			{
				Type = DescriptorType.UniformBuffer,
				DescriptorCount = (uint)frameCount
			},
			new DescriptorPoolSize
			{
				Type = DescriptorType.StorageBuffer,
				DescriptorCount = (uint)frameCount
			}
		);

		_frames = new FrameSlot[frameCount];
		for (var slot = 0; slot < frameCount; slot++)
		{
			var uniformBuffer = new VulkanBuffer<Matrix4x4>(
				context,
				1,
				BufferUsageFlags.UniformBufferBit,
				$"Tilemap global uniforms {slot}",
				mapped: true
			);
			var tileBuffer = new VulkanBuffer<VulkanGpuTile>(
				context,
				InitialTileCapacity,
				BufferUsageFlags.StorageBufferBit,
				$"Tilemap instances {slot}",
				mapped: true
			);
			var descriptorSet = VulkanDescriptorHelper.Allocate(
				context.Vk,
				context.Device,
				_descriptorPool,
				_setLayout
			);

			_frames[slot] = new FrameSlot(uniformBuffer, tileBuffer, descriptorSet);
			UpdateDescriptors(slot);
		}
	}


	public void BeginFrame()
	{
		_payloads.Clear();
		_tileCount = 0;
	}


	public void Add(RenderList renderList, in TileMapDraw draw)
	{
		if (draw.Tiles.IsEmpty) return;

		if (draw.RectangleSize.X <= 0f || draw.RectangleSize.Y <= 0f)
		{
			throw new ArgumentOutOfRangeException(
				nameof(draw),
				"Tile size must be positive."
			);
		}

		var texture = _textures.Resolve(draw.Texture);
		EnsureCapacity(_payloads.Count + 1);
		var payloadIndex = _payloads.Count;
		_payloads.Add(new TileMapPayload(
			draw,
			texture,
			new Vector2(draw.Texture.Width, draw.Texture.Height)
		));

		renderList.BeginPipeline(PipelineIndex);
		renderList.Add(draw.Layer, draw.Depth, texture.Key.Handle, payloadIndex);
	}


	public void Prepare(
		ReadOnlySpan<RenderItem> items,
		int frameSlot,
		in CameraRenderState view
	)
	{
		if (items.Length == 0) return;

		_tileCount = 0;
		var preparedCount = 0;

		foreach (ref readonly var item in items)
		{
			var payload = _payloads[item.PayloadIndex];
			var tiles = payload.Draw.Tiles.Span;
			var tileOffset = _tileCount;
			EnsureTileCapacity(_tileCount + tiles.Length);

			var inverseTextureSize = new Vector2(
				1f / payload.TextureSize.X,
				1f / payload.TextureSize.Y
			);

			foreach (var tile in tiles)
			{
				_tiles[_tileCount++] = new VulkanGpuTile
				{
					Position = tile.GridPosition,
					Uv = tile.UvPosition * inverseTextureSize
				};
			}

			_preparedSlotByPayload[item.PayloadIndex] = preparedCount;
			_prepared[preparedCount++] = new PreparedTileMap(
				tileOffset,
				tiles.Length,
				payload.Texture,
				payload.Draw.Transform,
				payload.Draw.RectangleSize * inverseTextureSize,
				new Vector2(0.5f) * inverseTextureSize,
				payload.Draw.Scissor
			);
		}

		if (_tileCount == 0) return;

		var frame = _frames[frameSlot];
		frame.GlobalUniform.GetSpan()[0] = view.ViewProjection;
		frame.Tiles.Upload(
			_tiles.AsSpan(0, _tileCount),
			$"Tilemap instances {frameSlot}"
		);
		UpdateDescriptors(frameSlot);
	}


	public unsafe void DrawRun(
		ReadOnlySpan<RenderItem> items,
		int frameSlot,
		CommandBuffer commandBuffer,
		Extent2D extent
	)
	{
		if (items.Length == 0) return;

		var frame = _frames[frameSlot];
		var vk = _context.Vk;

		vk.CmdBindPipeline(commandBuffer, PipelineBindPoint.Graphics, _pipeline);

		var descriptorSet = frame.DescriptorSet;
		vk.CmdBindDescriptorSets(
			commandBuffer,
			PipelineBindPoint.Graphics,
			_pipelineLayout,
			0,
			1,
			&descriptorSet,
			0,
			null
		);

		foreach (ref readonly var item in items)
		{
			var prepared = _prepared[_preparedSlotByPayload[item.PayloadIndex]];
			if (prepared.TileCount == 0) continue;

			var textureSet = prepared.Texture.DescriptorSet;
			vk.CmdBindDescriptorSets(
				commandBuffer,
				PipelineBindPoint.Graphics,
				_pipelineLayout,
				1,
				1,
				&textureSet,
				0,
				null
			);

			VulkanGraphicsPipelineHelper.SetScissor(
				_context,
				commandBuffer,
				extent,
				prepared.Scissor
			);

			var pushConstants = new VulkanTilePushConstants
			{
				MapTransform = prepared.Transform,
				UvSize = prepared.UvSize,
				HalfTexel = prepared.HalfTexel,
				BaseInstance = (uint)prepared.TileOffset
			};

			vk.CmdPushConstants(
				commandBuffer,
				_pipelineLayout,
				ShaderStageFlags.VertexBit,
				0,
				(uint)Marshal.SizeOf<VulkanTilePushConstants>(),
				&pushConstants
			);

			vk.CmdDraw(
				commandBuffer,
				4,
				(uint)prepared.TileCount,
				0,
				0
			);
		}
	}


	public unsafe void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		var vk = _context.Vk;
		var device = _context.Device;

		vk.DestroyPipeline(device, _pipeline, null);
		vk.DestroyPipelineLayout(device, _pipelineLayout, null);
		vk.DestroyDescriptorPool(device, _descriptorPool, null);
		vk.DestroyDescriptorSetLayout(device, _setLayout, null);

		foreach (var frame in _frames)
		{
			frame.Tiles.Dispose();
			frame.GlobalUniform.Dispose();
		}
	}


	private void UpdateDescriptors(int frameSlot)
	{
		var frame = _frames[frameSlot];
		VulkanDescriptorHelper.UpdateUniformAndStorage(
			_context.Vk,
			_context.Device,
			frame.DescriptorSet,
			frame.GlobalUniform.Buffer.Buffer,
			(ulong)Marshal.SizeOf<Matrix4x4>(),
			frame.Tiles.Buffer.Buffer,
			frame.Tiles.Buffer.Size.InByte
		);
	}


	private void EnsureCapacity(int capacity)
	{
		if (_capacity >= capacity) return;

		var newCapacity = Math.Max(capacity, _capacity * 2);
		Array.Resize(ref _prepared, newCapacity);
		Array.Resize(ref _preparedSlotByPayload, newCapacity);
		_capacity = newCapacity;
	}


	private void EnsureTileCapacity(int capacity)
	{
		if (_tiles.Length >= capacity) return;
		Array.Resize(ref _tiles, Math.Max(capacity, _tiles.Length * 2));
	}



	private sealed class FrameSlot(
		VulkanBuffer<Matrix4x4> globalUniform,
		VulkanBuffer<VulkanGpuTile> tiles,
		DescriptorSet descriptorSet
	)
	{
		public VulkanBuffer<Matrix4x4> GlobalUniform { get; } = globalUniform;
		public VulkanBuffer<VulkanGpuTile> Tiles { get; } = tiles;
		public DescriptorSet DescriptorSet { get; } = descriptorSet;
	}



	private readonly record struct TileMapPayload(
		TileMapDraw Draw,
		VulkanTextureEntry Texture,
		Vector2 TextureSize
	);



	private readonly record struct PreparedTileMap(
		int TileOffset,
		int TileCount,
		VulkanTextureEntry Texture,
		Matrix4x4 Transform,
		Vector2 UvSize,
		Vector2 HalfTexel,
		ScissorRect? Scissor
	);
}



[StructLayout(LayoutKind.Sequential)]
internal struct VulkanGpuTile
{
	public Vector2 Position;
	public Vector2 Uv;
}



[StructLayout(LayoutKind.Sequential)]
internal struct VulkanTilePushConstants
{
	public Matrix4x4 MapTransform;
	public Vector2 UvSize;
	public Vector2 HalfTexel;
	public uint BaseInstance;
}



using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Rendering;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Graphics;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan;



internal sealed class VulkanSpritePipeline : IDisposable
{
	private const int InitialCapacity = 100;
	private const int PipelineIndex = 0;

	private readonly VulkanGraphicsContext _context;
	private readonly VulkanTextureRegistry _textures;
	private readonly int _frameCount;
	private readonly DescriptorSetLayout _setLayout;
	private readonly PipelineLayout _pipelineLayout;
	private readonly Pipeline _pipeline;
	private readonly DescriptorPool _descriptorPool;
	private readonly FrameSlot[] _frames;

	private readonly List<SpritePayload> _payloads = [];
	private VulkanGpuSprite[] _preparedSprites = new VulkanGpuSprite[InitialCapacity];
	private VulkanTextureEntry[] _preparedTextures = new VulkanTextureEntry[InitialCapacity];
	private ScissorRect?[] _preparedScissors = new ScissorRect?[InitialCapacity];
	private int[] _preparedSlotByPayload = new int[InitialCapacity];
	private int _capacity = InitialCapacity;
	private bool _disposed;


	public VulkanSpritePipeline(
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
					Size = sizeof(uint)
				}
			]
		);

		_pipeline = VulkanGraphicsPipelineHelper.CreatePipeline(
			context,
			renderPass,
			_pipelineLayout,
			"sprite.vert.spv",
			"sprite.frag.spv",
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
				$"Sprite global uniforms {slot}",
				mapped: true
			);
			var spriteBuffer = new VulkanBuffer<VulkanGpuSprite>(
				context,
				InitialCapacity,
				BufferUsageFlags.StorageBufferBit,
				$"Sprite instances {slot}",
				mapped: true
			);
			var descriptorSet = VulkanDescriptorHelper.Allocate(
				context.Vk,
				context.Device,
				_descriptorPool,
				_setLayout
			);

			_frames[slot] = new FrameSlot(uniformBuffer, spriteBuffer, descriptorSet);
			UpdateDescriptors(slot);
		}
	}


	public void BeginFrame() => _payloads.Clear();


	public void Add(RenderList renderList, in SpriteDraw draw)
	{
		var texture = _textures.Resolve(draw.Texture);
		EnsureCapacity(_payloads.Count + 1);

		var payloadIndex = _payloads.Count;
		_payloads.Add(new SpritePayload(
			new VulkanGpuSprite
			{
				Transform = draw.Transform,
				TextureRect = draw.TextureRect,
				Color = draw.Color,
				Pivot = draw.Pivot
			},
			texture,
			draw.Scissor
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

		var preparedCount = 0;
		foreach (ref readonly var item in items)
		{
			var payload = _payloads[item.PayloadIndex];
			_preparedSprites[preparedCount] = payload.Sprite;
			_preparedTextures[preparedCount] = payload.Texture;
			_preparedScissors[preparedCount] = payload.Scissor;
			_preparedSlotByPayload[item.PayloadIndex] = preparedCount;
			preparedCount++;
		}

		if (preparedCount == 0) return;

		var frame = _frames[frameSlot];
		frame.GlobalUniform.GetSpan()[0] = view.ViewProjection;
		frame.Sprites.Upload(
			_preparedSprites.AsSpan(0, preparedCount),
			$"Sprite instances {frameSlot}"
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

		var slot = _preparedSlotByPayload[items[0].PayloadIndex];
		var endSlot = slot + items.Length;

		while (slot < endSlot)
		{
			var texture = _preparedTextures[slot];
			var scissor = _preparedScissors[slot];
			var batchEnd = slot + 1;

			while (
				batchEnd < endSlot &&
				ReferenceEquals(_preparedTextures[batchEnd], texture) &&
				Equals(_preparedScissors[batchEnd], scissor)
			)
			{
				batchEnd++;
			}

			var textureSet = texture.DescriptorSet;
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
				scissor
			);

			var baseInstance = (uint)slot;
			vk.CmdPushConstants(
				commandBuffer,
				_pipelineLayout,
				ShaderStageFlags.VertexBit,
				0,
				sizeof(uint),
				&baseInstance
			);

			vk.CmdDraw(commandBuffer, 4, (uint)(batchEnd - slot), 0, 0);
			slot = batchEnd;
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
			frame.Sprites.Dispose();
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
			frame.Sprites.Buffer.Buffer,
			frame.Sprites.Buffer.Size.InByte
		);
	}


	private void EnsureCapacity(int capacity)
	{
		if (_capacity >= capacity) return;

		var newCapacity = Math.Max(capacity, _capacity * 2);
		Array.Resize(ref _preparedSprites, newCapacity);
		Array.Resize(ref _preparedTextures, newCapacity);
		Array.Resize(ref _preparedScissors, newCapacity);
		Array.Resize(ref _preparedSlotByPayload, newCapacity);
		_capacity = newCapacity;
	}



	private sealed class FrameSlot(
		VulkanBuffer<Matrix4x4> globalUniform,
		VulkanBuffer<VulkanGpuSprite> sprites,
		DescriptorSet descriptorSet
	)
	{
		public VulkanBuffer<Matrix4x4> GlobalUniform { get; } = globalUniform;
		public VulkanBuffer<VulkanGpuSprite> Sprites { get; } = sprites;
		public DescriptorSet DescriptorSet { get; } = descriptorSet;
	}



	private readonly record struct SpritePayload(
		VulkanGpuSprite Sprite,
		VulkanTextureEntry Texture,
		ScissorRect? Scissor
	);
}



[StructLayout(LayoutKind.Sequential)]
internal struct VulkanGpuSprite
{
	public Matrix4x4 Transform;
	public Vector4 TextureRect;
	public Vector4 Color;
	public Vector2 Pivot;
	public Vector2 Padding;
}



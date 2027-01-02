using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Rendering;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Graphics;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan;



internal sealed class VulkanTrianglePipeline : IDisposable
{
	private const int InitialVertexCapacity = 4096;
	private const int InitialIndexCapacity = 8192;
	private const int PipelineIndex = 2;

	private readonly VulkanGraphicsContext _context;
	private readonly VulkanTextureRegistry _textures;
	private readonly VulkanTextureEntry _whiteTexture;
	private readonly int _frameCount;
	private readonly PipelineLayout _pipelineLayout;
	private readonly Pipeline _pipeline;
	private readonly FrameSlot[] _frames;

	private readonly List<TrianglePayload> _payloads = [];
	private PreparedDraw[] _prepared = new PreparedDraw[InitialIndexCapacity];
	private RenderVertex[] _vertices = new RenderVertex[InitialVertexCapacity];
	private uint[] _indices = new uint[InitialIndexCapacity];
	private int _vertexCount;
	private int _indexCount;
	private bool _disposed;


	public VulkanTrianglePipeline(
		VulkanGraphicsContext context,
		RenderPass renderPass,
		VulkanTextureRegistry textures,
		VulkanTextureEntry whiteTexture,
		int frameCount
	)
	{
		_context = context;
		_textures = textures;
		_whiteTexture = whiteTexture;
		_frameCount = frameCount;

		_pipelineLayout = VulkanGraphicsPipelineHelper.CreatePipelineLayout(
			context,
			[textures.TextureDescriptorSetLayout],
			[
				new PushConstantRange
				{
					StageFlags = ShaderStageFlags.VertexBit,
					Offset = 0,
					Size = (uint)Marshal.SizeOf<VulkanTrianglePushConstants>()
				}
			]
		);

		_pipeline = VulkanGraphicsPipelineHelper.CreatePipeline(
			context,
			renderPass,
			_pipelineLayout,
			"triangle.vert.spv",
			"triangle.frag.spv",
			PrimitiveTopology.TriangleList,
			hasVertexInput: true,
			vertexStride: (uint)Marshal.SizeOf<RenderVertex>(),
			vertexAttributes:
			[
				new VertexInputAttributeDescription
				{
					Location = 0,
					Binding = 0,
					Format = Format.R32G32B32Sfloat,
					Offset = (uint)Marshal.OffsetOf<RenderVertex>(
						nameof(RenderVertex.Position)
					)
				},
				new VertexInputAttributeDescription
				{
					Location = 1,
					Binding = 0,
					Format = Format.R32G32B32A32Sfloat,
					Offset = (uint)Marshal.OffsetOf<RenderVertex>(
						nameof(RenderVertex.Color)
					)
				},
				new VertexInputAttributeDescription
				{
					Location = 2,
					Binding = 0,
					Format = Format.R32G32Sfloat,
					Offset = (uint)Marshal.OffsetOf<RenderVertex>(
						nameof(RenderVertex.TextureCoordinate)
					)
				}
			]
		);

		_frames = new FrameSlot[frameCount];
		for (var slot = 0; slot < frameCount; slot++)
		{
			_frames[slot] = new FrameSlot(
				new VulkanBuffer<RenderVertex>(
					context,
					InitialVertexCapacity,
					BufferUsageFlags.VertexBufferBit,
					$"Triangle vertices {slot}",
					mapped: true
				),
				new VulkanBuffer<uint>(
					context,
					InitialIndexCapacity,
					BufferUsageFlags.IndexBufferBit,
					$"Triangle indices {slot}",
					mapped: true
				)
			);
		}
	}


	public void BeginFrame()
	{
		_payloads.Clear();
		_vertexCount = 0;
		_indexCount = 0;
	}


	public void Add(RenderList renderList, in TriangleDraw draw)
	{
		if (draw.Vertices.Length < 3) return;

		var payloadIndex = _payloads.Count;
		_payloads.Add(new TrianglePayload(draw));

		renderList.BeginPipeline(PipelineIndex);
		renderList.Add(draw.Layer, draw.Depth, 0u, payloadIndex);
	}


	public void Prepare(
		ReadOnlySpan<RenderItem> items,
		int frameSlot,
		in CameraRenderState view
	)
	{
		_vertexCount = 0;
		_indexCount = 0;

		if (items.Length == 0) return;

		EnsurePreparedCapacity(_payloads.Count);

		foreach (ref readonly var item in items)
		{
			var draw = _payloads[item.PayloadIndex].Draw;
			var vertexStart = _vertexCount;

			EnsureCapacity(
				_vertexCount + draw.Vertices.Length,
				_indexCount + GetIndexCount(in draw)
			);
			draw.Vertices.Span.CopyTo(_vertices.AsSpan(vertexStart));
			_vertexCount += draw.Vertices.Length;

			var indexStart = _indexCount;
			if (draw.Indices.IsEmpty)
			{
				for (var index = 0; index < draw.Vertices.Length; index++)
				{
					_indices[_indexCount++] = (uint)(vertexStart + index);
				}
			}
			else
			{
				foreach (var index in draw.Indices.Span)
				{
					_indices[_indexCount++] = (uint)(vertexStart + (int)index);
				}
			}

			_prepared[item.PayloadIndex] = new PreparedDraw(
				indexStart,
				_indexCount - indexStart,
				draw.Texture is null
					? _whiteTexture
					: _textures.Resolve(draw.Texture),
				draw.Space,
				draw.Transform,
				draw.Scissor,
				view.ViewProjection
			);
		}

		if (_vertexCount == 0) return;

		var frame = _frames[frameSlot];
		frame.Vertices.Upload(
			_vertices.AsSpan(0, _vertexCount),
			$"Triangle vertices {frameSlot}"
		);
		frame.Indices.Upload(
			_indices.AsSpan(0, _indexCount),
			$"Triangle indices {frameSlot}"
		);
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

		var vertexBuffer = frame.Vertices.Buffer.Buffer;
		ulong vertexOffset = 0;
		vk.CmdBindVertexBuffers(commandBuffer, 0, 1, &vertexBuffer, &vertexOffset);

		var indexBuffer = frame.Indices.Buffer.Buffer;
		vk.CmdBindIndexBuffer(
			commandBuffer,
			indexBuffer,
			0,
			IndexType.Uint32
		);

		var screenProjection = Matrix4x4.CreateOrthographicOffCenter(
			0,
			extent.Width,
			extent.Height,
			0,
			-1,
			1
		);

		foreach (ref readonly var item in items)
		{
			var prepared = _prepared[item.PayloadIndex];
			if (prepared.IndexCount == 0) continue;

			var textureSet = prepared.Texture.DescriptorSet;
			vk.CmdBindDescriptorSets(
				commandBuffer,
				PipelineBindPoint.Graphics,
				_pipelineLayout,
				0,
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

			var pushConstants = new VulkanTrianglePushConstants
			{
				Projection = prepared.Space == RenderSpace.Screen
					? screenProjection
					: prepared.ViewProjection,
				Transform = prepared.Transform
			};

			vk.CmdPushConstants(
				commandBuffer,
				_pipelineLayout,
				ShaderStageFlags.VertexBit,
				0,
				(uint)Marshal.SizeOf<VulkanTrianglePushConstants>(),
				&pushConstants
			);

			vk.CmdDrawIndexed(
				commandBuffer,
				(uint)prepared.IndexCount,
				1,
				(uint)prepared.IndexStart,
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

		foreach (var frame in _frames)
		{
			frame.Indices.Dispose();
			frame.Vertices.Dispose();
		}
	}


	private static int GetIndexCount(in TriangleDraw draw) =>
		draw.Indices.IsEmpty ? draw.Vertices.Length : draw.Indices.Length;


	private void EnsureCapacity(int vertexCapacity, int indexCapacity)
	{
		if (_vertices.Length < vertexCapacity)
		{
			Array.Resize(
				ref _vertices,
				Math.Max(vertexCapacity, _vertices.Length * 2)
			);
		}

		if (_indices.Length < indexCapacity)
		{
			Array.Resize(
				ref _indices,
				Math.Max(indexCapacity, _indices.Length * 2)
			);
		}
	}


	private void EnsurePreparedCapacity(int capacity)
	{
		if (_prepared.Length >= capacity) return;

		Array.Resize(
			ref _prepared,
			Math.Max(capacity, _prepared.Length * 2)
		);
	}



	private sealed class FrameSlot(
		VulkanBuffer<RenderVertex> vertices,
		VulkanBuffer<uint> indices
	)
	{
		public VulkanBuffer<RenderVertex> Vertices { get; } = vertices;
		public VulkanBuffer<uint> Indices { get; } = indices;
	}



	private readonly record struct TrianglePayload(TriangleDraw Draw);



	private readonly record struct PreparedDraw(
		int IndexStart,
		int IndexCount,
		VulkanTextureEntry Texture,
		RenderSpace Space,
		Matrix4x4 Transform,
		ScissorRect? Scissor,
		Matrix4x4 ViewProjection
	);
}



[StructLayout(LayoutKind.Sequential)]
internal struct VulkanTrianglePushConstants
{
	public Matrix4x4 Projection;
	public Matrix4x4 Transform;
}



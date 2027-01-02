using System.Numerics;
using NGame.Rendering;

namespace NGame.Platform.Web.Rendering;



internal sealed class WebGlTrianglePipeline(
	WebGlTextureRegistry textures
) : IRenderPipeline
{
	private const int InitialVertexCapacity = 4096;
	private const int InitialIndexCapacity = 8192;
	private const int PipelineIndex = 2;

	private readonly List<TrianglePayload> _payloads = [];
	private WebGlTriangleBatch[] _prepared = new WebGlTriangleBatch[InitialIndexCapacity];
	private int[] _preparedSlotByPayload = new int[InitialIndexCapacity];
	private RenderVertex[] _vertices = new RenderVertex[InitialVertexCapacity];
	private uint[] _indices = new uint[InitialIndexCapacity];
	private int _vertexCount;
	private int _indexCount;
	private int _preparedCount;
	private Matrix4x4 _cameraViewProjection;
	private Matrix4x4 _screenProjection;


	public void BeginFrame()
	{
		_payloads.Clear();
		_vertexCount = 0;
		_indexCount = 0;
		_preparedCount = 0;
	}


	public void Add(WebRenderList renderList, in TriangleDraw draw)
	{
		if (draw.Vertices.Length < 3) return;

		var payloadIndex = _payloads.Count;
		_payloads.Add(new TrianglePayload(draw));

		renderList.BeginPipeline(PipelineIndex);
		renderList.Add(draw.Layer, draw.Depth, 0u, payloadIndex);
	}


	public void Prepare(
		ReadOnlySpan<WebRenderItem> items,
		Vector2 viewportSize,
		Matrix4x4 cameraViewProjection
	)
	{
		_vertexCount = 0;
		_indexCount = 0;
		_preparedCount = 0;
		_cameraViewProjection = cameraViewProjection;
		_screenProjection = Matrix4x4.CreateOrthographicOffCenter(
			0,
			viewportSize.X,
			viewportSize.Y,
			0,
			-1,
			1
		);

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

			var scissor = draw.Scissor;
			var projection = draw.Space == RenderSpace.Screen
				? _screenProjection
				: _cameraViewProjection;
			var textureHandle = draw.Texture is null
				? 0u
				: textures.ResolveHandle(draw.Texture);

			_preparedSlotByPayload[item.PayloadIndex] = _preparedCount;
			_prepared[_preparedCount++] = new WebGlTriangleBatch
			{
				Texture = textureHandle,
				Transform = draw.Transform,
				Projection = projection,
				IndexStart = indexStart,
				IndexCount = _indexCount - indexStart,
				ScissorX = scissor?.X ?? 0,
				ScissorY = scissor?.Y ?? 0,
				ScissorWidth = scissor?.Width ?? 0,
				ScissorHeight = scissor?.Height ?? 0,
				HasScissor = scissor.HasValue ? 1 : 0,
			};
		}
	}


	public unsafe void DrawRun(ReadOnlySpan<WebRenderItem> items)
	{
		if (items.Length == 0 || _vertexCount == 0 || _indexCount == 0) return;

		var slot = _preparedSlotByPayload[items[0].PayloadIndex];
		fixed (WebGlTriangleBatch* batches = &_prepared[slot])
		fixed (RenderVertex* vertices = _vertices)
		fixed (uint* indices = _indices)
		{
			WebGlNative.ng_webgl_draw_triangles(
				batches,
				items.Length,
				vertices,
				_vertexCount,
				indices,
				_indexCount
			);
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
		if (_prepared.Length < capacity)
		{
			Array.Resize(
				ref _prepared,
				Math.Max(capacity, _prepared.Length * 2)
			);
		}

		if (_preparedSlotByPayload.Length < capacity)
		{
			Array.Resize(
				ref _preparedSlotByPayload,
				Math.Max(capacity, _preparedSlotByPayload.Length * 2)
			);
		}
	}



	private readonly record struct TrianglePayload(TriangleDraw Draw);
}

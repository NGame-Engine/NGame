using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Rendering.SilkNet.Apis;
using NGame.Rendering.SilkNet.Graphics;
using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Pipelines;



internal sealed class TrianglePipeline : IRenderPipeline
{
	private const int InitialVertexCapacity = 4096;
	private const int InitialIndexCapacity = 8192;
	private const int PipelineIndex = 2;

	private readonly GlApi _lowLevel;
	private readonly TextureRegistry _textures;
	private readonly uint _vertexArray;
	private readonly uint _vertexBuffer;
	private readonly uint _indexBuffer;
	private readonly uint _program;
	private readonly int _projectionLocation;
	private readonly int _transformLocation;
	private readonly uint _whiteTexture;

	private readonly List<TrianglePayload> _payloads = [];
	private PreparedDraw[] _prepared = new PreparedDraw[InitialIndexCapacity];
	private RenderVertex[] _vertices = new RenderVertex[InitialVertexCapacity];
	private uint[] _indices = new uint[InitialIndexCapacity];
	private int _vertexCount;
	private int _indexCount;


	public TrianglePipeline(GlApi lowLevel, TextureRegistry textures, GlDialect dialect)
	{
		_lowLevel = lowLevel;
		_textures = textures;

		_vertexArray = lowLevel.GenVertexArray();
		lowLevel.BindVertexArray(_vertexArray);

		_vertexBuffer = lowLevel.CreateBuffer(
			new RenderVertex[InitialVertexCapacity],
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw
		);
		_indexBuffer = lowLevel.CreateBuffer(
			new uint[InitialIndexCapacity],
			BufferTargetARB.ElementArrayBuffer,
			BufferUsageARB.DynamicDraw
		);

		var stride = (uint)Marshal.SizeOf<RenderVertex>();
		SetupAttribute(
			0u,
			3,
			(uint)Marshal.OffsetOf<RenderVertex>(nameof(RenderVertex.Position)),
			stride
		);
		SetupAttribute(
			1u,
			4,
			(uint)Marshal.OffsetOf<RenderVertex>(nameof(RenderVertex.Color)),
			stride
		);
		SetupAttribute(
			2u,
			2,
			(uint)Marshal.OffsetOf<RenderVertex>(nameof(RenderVertex.TextureCoordinate)),
			stride
		);

		_program = ShaderCompiler.Compile(lowLevel, dialect, "triangle");
		_projectionLocation = lowLevel.GetUniformLocation(_program, "uProjection");
		_transformLocation = lowLevel.GetUniformLocation(_program, "uTransform");

		_whiteTexture = lowLevel.CreateTexture(
			1u,
			1u,
			[byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue],
			TextureMinFilter.Nearest,
			TextureMagFilter.Nearest,
			TextureWrapMode.ClampToEdge,
			TextureWrapMode.ClampToEdge
		);
	}


	private void SetupAttribute(uint location, int componentCount, uint offset, uint stride)
	{
		_lowLevel.EnableVertexAttribute(location);
		_lowLevel.SetVertexAttribPointer(
			location,
			componentCount,
			VertexAttribPointerType.Float,
			false,
			stride,
			(nint)offset
		);
		_lowLevel.SetVertexAttribDivisor(location, 0u);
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


	public void Prepare(ReadOnlySpan<RenderItem> items, in RenderView view)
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
				draw.Texture,
				draw.Space,
				draw.Transform,
				draw.Scissor,
				view.CameraViewProjection
			);
		}

		if (_vertexCount == 0) return;

		_lowLevel.BindVertexArray(_vertexArray);
		_lowLevel.SetBufferData(
			_vertexBuffer,
			_vertices.AsSpan(0, _vertexCount),
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw
		);
		_lowLevel.SetBufferData(
			_indexBuffer,
			_indices.AsSpan(0, _indexCount),
			BufferTargetARB.ElementArrayBuffer,
			BufferUsageARB.DynamicDraw
		);
	}


	public void DrawRun(ReadOnlySpan<RenderItem> items)
	{
		if (items.Length == 0) return;

		_lowLevel.UseProgram(_program);
		_lowLevel.BindVertexArray(_vertexArray);

		var viewport = _lowLevel.ViewportSize;
		var screenProjection = Matrix4x4.CreateOrthographicOffCenter(
			0,
			viewport.X,
			viewport.Y,
			0,
			-1,
			1
		);

		foreach (ref readonly var item in items)
		{
			var prepared = _prepared[item.PayloadIndex];
			if (prepared.IndexCount == 0) continue;

			var projection = prepared.Space == RenderSpace.Screen
				? screenProjection
				: prepared.ViewProjection;
			_lowLevel.SetUniformMatrix4(_projectionLocation, projection);
			_lowLevel.SetUniformMatrix4(_transformLocation, prepared.Transform);

			var textureHandle = prepared.Texture is null
				? _whiteTexture
				: _textures.ResolveHandle(prepared.Texture);
			_lowLevel.BindTexture(textureHandle);

			ScissorHelper.Apply(_lowLevel, prepared.Scissor);
			_lowLevel.DrawTriangles(
				(uint)prepared.IndexCount,
				(nint)(prepared.IndexStart * sizeof(uint))
			);
		}

		_lowLevel.SetScissorEnabledStatus(false);
	}


	public void Destroy()
	{
		_lowLevel.SetScissorEnabledStatus(false);
		_lowLevel.DeleteVertexArray(_vertexArray);
		_lowLevel.DeleteBuffer(_vertexBuffer);
		_lowLevel.DeleteBuffer(_indexBuffer);
		_lowLevel.DeleteProgram(_program);
		_lowLevel.DeleteTextures([_whiteTexture]);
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



	private readonly record struct TrianglePayload(TriangleDraw Draw);



	private readonly record struct PreparedDraw(
		int IndexStart,
		int IndexCount,
		ITexture2D? Texture,
		RenderSpace Space,
		Matrix4x4 Transform,
		ScissorRect? Scissor,
		Matrix4x4 ViewProjection
	);
}

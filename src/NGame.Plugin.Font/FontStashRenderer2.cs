using System.Numerics;
using FontStashSharp;
using FontStashSharp.Interfaces;
using NGame.Rendering;

namespace NGame.Plugin.Font;



internal sealed class FontStashRenderer2(ITexture2DManager textureManager) : IFontRenderer
{
	private readonly List<RenderVertex> _vertices = [];
	private readonly List<uint> _indices = [];
	private IRenderFrame? _frame;
	private ITexture2D? _texture;
	private RenderSpace _space = RenderSpace.Screen;
	private int _layer;
	private float _depth;
	private Matrix4x4 _transform = Matrix4x4.Identity;


	public ITexture2DManager TextureManager { get; } = textureManager;


	public void BeginFrame(IRenderFrame frame)
	{
		_frame = frame;
		_texture = null;
		_vertices.Clear();
		_indices.Clear();
	}


	public void SetContext(
			int layer,
			float depth,
			RenderSpace space,
			Matrix4x4 transform
	)
	{
		Flush();
		_layer = layer;
		_depth = depth;
		_space = space;
		_transform = transform;
	}


	public void EndFrame()
	{
		Flush();
		_frame = null;
	}


	public void Begin()
	{
		_vertices.Clear();
		_indices.Clear();
		_texture = null;
	}


	public void DrawQuad(
			object texture,
			ref VertexPositionColorTexture topLeft,
			ref VertexPositionColorTexture topRight,
			ref VertexPositionColorTexture bottomLeft,
			ref VertexPositionColorTexture bottomRight
	)
	{
		if (texture is not ITexture2D texture2D)
		{
			throw new InvalidOperationException(
					"Font texture was not created by the engine texture service."
			);
		}

		if (!Equals(_texture, texture2D))
		{
			Flush();
			_texture = texture2D;
		}

		var vertexStart = _vertices.Count;
		_vertices.Add(ToRenderVertex(topLeft));
		_vertices.Add(ToRenderVertex(topRight));
		_vertices.Add(ToRenderVertex(bottomLeft));
		_vertices.Add(ToRenderVertex(bottomRight));

		_indices.Add((uint)vertexStart);
		_indices.Add((uint)(vertexStart + 1));
		_indices.Add((uint)(vertexStart + 2));
		_indices.Add((uint)(vertexStart + 2));
		_indices.Add((uint)(vertexStart + 1));
		_indices.Add((uint)(vertexStart + 3));
	}


	public void End() => Flush();


	public void Dispose()
	{
		_vertices.Clear();
		_indices.Clear();
	}


	private void Flush()
	{
		if (_frame == null || _texture == null || _vertices.Count == 0)
		{
			_vertices.Clear();
			_indices.Clear();
			_texture = null;
			return;
		}

		_frame.Draw(new TriangleDraw
		{
			Texture = _texture,
			Vertices = _vertices.ToArray(),
			Indices = _indices.ToArray(),
			Space = _space,
			Layer = _layer,
			Depth = _depth,
			Transform = _transform,
		});

		_vertices.Clear();
		_indices.Clear();
		_texture = null;
	}


	private static RenderVertex ToRenderVertex(
			in VertexPositionColorTexture vertex
	) =>
			new(
					vertex.Position,
					new Vector4(
							vertex.Color.R / 255f,
							vertex.Color.G / 255f,
							vertex.Color.B / 255f,
							vertex.Color.A / 255f
					),
					vertex.TextureCoordinate
			);
}

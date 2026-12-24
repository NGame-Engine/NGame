using System.Drawing;
using System.Numerics;
using FontStashSharp;
using FontStashSharp.Interfaces;
using Myra.Graphics2D;
using Myra.Platform;
using NGame.Rendering;

namespace NGame.Plugin.MyraUI;



internal sealed class MyraRenderer(ITexture2DManager textureManager) : IMyraRenderer
{
	private readonly List<RenderVertex> _vertices = [];
	private readonly List<uint> _indices = [];
	private IRenderFrame? _frame;
	private ITexture2D? _texture;
	private Rectangle _scissor = Rectangle.Empty;
	private RenderSpace _space = RenderSpace.Screen;
	private int _layer;
	private float _depth;
	private Matrix4x4 _transform = Matrix4x4.Identity;
	private ITexture2D? _whiteTexture;


	public ITexture2DManager TextureManager { get; } = textureManager;
	public RendererType RendererType => RendererType.Quad;


	public Rectangle Scissor
	{
		get => _scissor;
		set
		{
			if (_scissor == value) return;
			Flush();
			_scissor = value;
		}
	}


	public void BeginFrame(IRenderFrame frame)
	{
		_frame = frame;
		_scissor = new Rectangle(
				0,
				0,
				(int)frame.ViewportSize.X,
				(int)frame.ViewportSize.Y
		);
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


	public void Begin(TextureFiltering textureFiltering)
	{
		_vertices.Clear();
		_indices.Clear();
		_texture = null;
	}


	public void DrawSprite(
			object texture,
			Vector2 pos,
			Rectangle? src,
			FSColor color,
			float rotation,
			Vector2 scale,
			float depth
	) => throw new NotSupportedException();


	public void DrawQuad(
			object texture,
			ref VertexPositionColorTexture topLeft,
			ref VertexPositionColorTexture topRight,
			ref VertexPositionColorTexture bottomLeft,
			ref VertexPositionColorTexture bottomRight
	)
	{
		var texture2D = ResolveTexture(texture);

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


	public void End()
	{
		Flush();
	}


	public void Dispose()
	{
		_vertices.Clear();
		_indices.Clear();
	}


	private ITexture2D ResolveTexture(object? texture)
	{
		if (texture is ITexture2D texture2D) return texture2D;

		if (texture != null)
		{
			throw new InvalidOperationException(
					"Myra texture was not created by the engine texture service."
			);
		}

		if (_whiteTexture != null) return _whiteTexture;

		_whiteTexture = (ITexture2D)TextureManager.CreateTexture(1, 1);
		TextureManager.SetTextureData(
				_whiteTexture,
				new Rectangle(0, 0, 1, 1),
				[byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue]
		);
		return _whiteTexture;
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
			Scissor = new ScissorRect(
						_scissor.X,
						_scissor.Y,
						_scissor.Width,
						_scissor.Height
				),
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

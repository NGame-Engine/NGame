using System.Drawing;
using System.Numerics;
using FontStashSharp;
using FontStashSharp.Interfaces;
using Myra;
using Myra.Platform;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.Maths;
using Rectangle = System.Drawing.Rectangle;

namespace NGame.Platform.Desktop.Graphics.Gui;



public interface INGameMyraRenderer : IMyraRenderer
{
	void Resize(Vector2D<int> vector2D);
	void Destroy();
}



public class MyraRenderer(
	IGraphicsApi graphicsApi,
	ITexture2DManager textureManager,
	QuadShader quadShader,
	int maxQuadsPerBatch,
	Size windowSize,
	Rectangle scissor,
	QuadVertex[] vertices,
	uint vao,
	uint vbo,
	uint ibo
) : INGameMyraRenderer
{
	private int _quadCount;
	private GlTexture? _currentTexture;
	private TextureFiltering _currentFilter = TextureFiltering.Linear;
	private Size _windowSize = windowSize;

	public ITexture2DManager TextureManager { get; } = textureManager;
	public RendererType RendererType => RendererType.Quad;

	public Rectangle Scissor
	{
		get;
		set
		{
			field = value;
			ApplyScissor();
		}
	} = scissor;


	private void ApplyScissor() =>
		graphicsApi.Scissor(
			Scissor.X,
			_windowSize.Height - (Scissor.Y + Scissor.Height),
			Math.Max(0, Scissor.Width),
			Math.Max(0, Scissor.Height)
		);


	public void Resize(Vector2D<int> vector2D) => _windowSize = vector2D.ToSize();


	public void Begin(TextureFiltering textureFiltering)
	{
		graphicsApi.EnableScissor();
		ApplyScissor();

		_currentFilter = textureFiltering;

		var projection =
			Matrix4x4.CreateOrthographicOffCenter(
				0,
				_windowSize.Width,
				_windowSize.Height,
				0,
				-1,
				1
			);

		graphicsApi.UseProgram(quadShader.ProgramId);

		graphicsApi.UniformMatrix4(quadShader.ProjectionLocation, projection);
	}


	public void DrawSprite(
		object texture,
		Vector2 pos,
		Rectangle? src,
		FSColor color,
		float rotation,
		Vector2 scale,
		float depth
	)
	{
		throw new NotSupportedException();
	}


	public void DrawQuad(
		object texture,
		ref VertexPositionColorTexture topLeft,
		ref VertexPositionColorTexture topRight,
		ref VertexPositionColorTexture bottomLeft,
		ref VertexPositionColorTexture bottomRight
	)
	{
		var glTexture = (GlTexture?)texture;

		if (!Equals(glTexture, _currentTexture) || _quadCount == maxQuadsPerBatch)
		{
			Flush(glTexture);
		}

		_currentTexture = glTexture;

		int v = _quadCount * 4;
		vertices[v + 0] = QuadVertex.FromFontStashSharp(topLeft);
		vertices[v + 1] = QuadVertex.FromFontStashSharp(topRight);
		vertices[v + 2] = QuadVertex.FromFontStashSharp(bottomLeft);
		vertices[v + 3] = QuadVertex.FromFontStashSharp(bottomRight);
		_quadCount++;
	}


	public void End()
	{
		Flush(null);
		graphicsApi.DisableScissor();
	}


	private void Flush(GlTexture? nextTexture)
	{
		if (_quadCount > 0) DrawQuads(_currentTexture!, _quadCount);

		_quadCount = 0;
		_currentTexture = nextTexture;
	}


	private void DrawQuads(GlTexture texture, int quadCount)
	{
		graphicsApi.BindTexture(texture.Handle);

		if (_currentFilter == TextureFiltering.Linear)
		{
			graphicsApi.SetFilters(
				texture.Handle, SamplerFilter.Linear, SamplerFilter.Linear);
		}
		else
		{
			graphicsApi.SetFilters(
				texture.Handle, SamplerFilter.Nearest, SamplerFilter.Nearest);
		}

		graphicsApi.BindVertexArray(vao);

		graphicsApi.UpdateBuffer(BufferTarget.Array, vbo, vertices);

		graphicsApi.EnableBlend();
		graphicsApi.DrawTriangleElements(quadCount * 6);
	}


	public void Destroy()
	{
		graphicsApi.DeleteVertexArray(vao);
		graphicsApi.DeleteBuffer(vbo);
		graphicsApi.DeleteBuffer(ibo);
		graphicsApi.DeleteProgram(quadShader.ProgramId);
	}


	public void Dispose()
	{
	}
}

using System.Drawing;
using System.Numerics;
using FontStashSharp;
using FontStashSharp.Interfaces;
using Myra.Graphics2D;
using Myra.Platform;
using NGame.Platform.Desktop.Graphics.Apis;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using Rectangle = System.Drawing.Rectangle;

namespace NGame.Platform.Desktop.Graphics.Gui;



internal interface INgMyraRenderer : IMyraRenderer
{
	void Resize(Vector2D<int> vector2D);
}



internal class MyraRenderer(
	IView view,
	LowLevelCalls lowLevelCalls,
	QuadApi quadApi,
	ITexture2DManager textureManager
) : INgMyraRenderer
{
	public ITexture2DManager TextureManager { get; } = textureManager;
	public RendererType RendererType => RendererType.Quad;

	private Size _windowSize = view.FramebufferSize.ToSize();
	private Rectangle _scissor = new(Point.Empty, view.FramebufferSize.ToSize());

	public void Resize(Vector2D<int> vector2D) => _windowSize = vector2D.ToSize();


	public Rectangle Scissor
	{
		get => _scissor;
		set
		{
			_scissor = value;
			ApplyScissor();
		}
	}


	private void ApplyScissor() =>
		lowLevelCalls.ApplyScissor(
			_scissor.X,
			_windowSize.Height - (_scissor.Y + _scissor.Height),
			(uint)Math.Max(0, _scissor.Width),
			(uint)Math.Max(0, _scissor.Height)
		);


	public void Begin(TextureFiltering textureFiltering)
	{
		lowLevelCalls.SetScissorEnabledStatus(true);
		ApplyScissor();

		var projection =
			Matrix4x4.CreateOrthographicOffCenter(
				0,
				_windowSize.Width,
				_windowSize.Height,
				0,
				-1,
				1
			);

		quadApi.PrepareQuadShader(projection);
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
		var glTexture = (TextureKey?)texture;
		quadApi.DrawQuad(glTexture, topLeft, topRight, bottomLeft, bottomRight);
	}


	public void End()
	{
		quadApi.FinishDrawingQuads();
		lowLevelCalls.SetScissorEnabledStatus(false);
	}


	public void Dispose()
	{
	}
}

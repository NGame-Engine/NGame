using System.Numerics;
using FontStashSharp;
using FontStashSharp.Interfaces;
using Myra;
using Myra.Platform;
using NGame.Platform.Desktop.Graphics.Apis;
using Rectangle = System.Drawing.Rectangle;

namespace NGame.Platform.Desktop.Graphics.Gui;



public class MyraRenderer(
	IGraphicsApi graphicsApi,
	ITexture2DManager textureManager
) : IMyraRenderer
{
	public ITexture2DManager TextureManager { get; } = textureManager;
	public RendererType RendererType => RendererType.Quad;

	public Rectangle Scissor
	{
		get => graphicsApi.QuadApi.GetScissor();
		set => graphicsApi.QuadApi.SetScissor(value);
	}


	public void Begin(TextureFiltering textureFiltering)
	{
		graphicsApi.QuadApi.PrepareForDrawingQuads(textureFiltering);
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
		var glTexture = (TextureKey?)texture;

		graphicsApi.QuadApi.DrawQuad(
			glTexture, topLeft, topRight, bottomLeft, bottomRight);
	}


	public void End()
	{
		graphicsApi.QuadApi.FinishDrawingQuads();
	}


	public void Dispose()
	{
	}
}

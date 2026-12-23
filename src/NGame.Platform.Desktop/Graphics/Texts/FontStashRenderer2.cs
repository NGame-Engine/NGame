using System.Numerics;
using FontStashSharp.Interfaces;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Texts;



internal class FontStashRenderer2(
	ITexture2DManager textureManager,
	QuadApi quadApi
)
	: IFontRenderer
{
	public ITexture2DManager TextureManager { get; } = textureManager;


	public void Begin(Matrix4x4 projection) => quadApi.PrepareQuadShader(projection);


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


	public void End() => quadApi.FinishDrawingQuads();
}

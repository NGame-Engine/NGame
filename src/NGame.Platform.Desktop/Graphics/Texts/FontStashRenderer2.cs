using System.Numerics;
using FontStashSharp.Interfaces;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Common;

namespace NGame.Platform.Desktop.Graphics.Texts;



public class FontStashRenderer2(
	IGraphicsApi graphicsApi,
	ITexture2DManager textureManager,
	QuadVertex[] vertices,
	uint vao,
	uint vbo,
	uint ibo,
	QuadShader quadShader,
	int maxQuadsPerBatch
)
	: IFontRenderer
{
	private int _quadCount;
	private GlTexture? _currentTexture;

	public ITexture2DManager TextureManager { get; } = textureManager;


	public void Begin(Matrix4x4 projection)
	{
		graphicsApi.UseProgram(quadShader.ProgramId);
		graphicsApi.UniformMatrix4(quadShader.ProjectionLocation, projection);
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


	private void Flush(GlTexture? nextTexture)
	{
		if (_quadCount > 0) DrawQuads(_currentTexture!, _quadCount);

		_quadCount = 0;
		_currentTexture = nextTexture;
	}


	private  void DrawQuads(GlTexture tex, int quadCount)
	{
		graphicsApi.BindTexture(tex.Handle);
		graphicsApi.BindVertexArray(vao);
		graphicsApi.UpdateBuffer(BufferTarget.Array, vbo, vertices);
		graphicsApi.EnableBlend();
		graphicsApi.DrawTriangleElements(quadCount * 6);
	}


	public void End()
	{
		Flush(null);
		_currentTexture = null;
	}


	public void Destroy()
	{
		graphicsApi.DeleteVertexArray(vao);
		graphicsApi.DeleteBuffer(vbo);
		graphicsApi.DeleteBuffer(ibo);
		graphicsApi.DeleteProgram(quadShader.ProgramId);
	}
}

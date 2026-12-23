using System.Numerics;
using FontStashSharp.Interfaces;
using NGame.Platform.Desktop.Graphics.Common;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class QuadApi(
	LowLevelCalls lowLevelCalls,
	QuadShader quadShader,
	int maxQuadsPerBatch,
	QuadVertex[] vertices,
	uint vao,
	GlVertexBuffer vertexBuffer,
	GlBuffer indexBuffer
)
{
	private int _quadCount;
	private TextureKey? _currentTexture;


	public void PrepareQuadShader(Matrix4x4 projection)
	{
		lowLevelCalls.PrepareQuadShader(
			quadShader.ProgramId,
			quadShader.ProjectionLocation,
			projection
		);
	}


	public void DrawQuad(
		TextureKey? texture,
		VertexPositionColorTexture topLeft,
		VertexPositionColorTexture topRight,
		VertexPositionColorTexture bottomLeft,
		VertexPositionColorTexture bottomRight
	)
	{
		if (!Equals(texture, _currentTexture) || _quadCount == maxQuadsPerBatch)
		{
			Flush(texture);
		}

		_currentTexture = texture;

		int v = _quadCount * 4;
		vertices[v + 0] = QuadVertex.FromFontStashSharp(topLeft);
		vertices[v + 1] = QuadVertex.FromFontStashSharp(topRight);
		vertices[v + 2] = QuadVertex.FromFontStashSharp(bottomLeft);
		vertices[v + 3] = QuadVertex.FromFontStashSharp(bottomRight);
		_quadCount++;
	}


	public void FinishDrawingQuads()
	{
		Flush(null);
	}


	private void Flush(TextureKey? nextTexture)
	{
		if (_quadCount > 0) DrawTriangles(_currentTexture!, _quadCount);

		_quadCount = 0;
		_currentTexture = nextTexture;
	}


	private void DrawTriangles(TextureKey texture, int quadCount)
	{
		lowLevelCalls.BindTexture(texture.Handle);
		lowLevelCalls.BindVertexArray(vao);

		vertexBuffer.UpdateData(vertices);
		vertexBuffer.BindVertexBuffer();

		lowLevelCalls.EnableDefaultBlending();
		lowLevelCalls.DrawTriangles((uint)quadCount * 6);
	}


	public void Destroy()
	{
		lowLevelCalls.DeleteVertexArray(vao);
		vertexBuffer.Delete();
		indexBuffer.Delete();
		lowLevelCalls.DeleteProgram(quadShader.ProgramId);
	}
}

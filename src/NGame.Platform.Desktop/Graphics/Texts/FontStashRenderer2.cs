using System.Numerics;
using FontStashSharp.Interfaces;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Texts;



public class FontStashRenderer2(
	GL gl,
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


	public unsafe void Begin(Matrix4x4 projection)
	{
		gl.UseProgram(quadShader.ProgramId);
		gl.UniformMatrix4(quadShader.ProjectionLocation, 1, false, (float*)&projection);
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


	private unsafe void DrawQuads(GlTexture tex, int quadCount)
	{
		gl.ActiveTexture(TextureUnit.Texture0);
		gl.BindTexture(TextureTarget.Texture2D, tex.Handle);

		gl.BindVertexArray(vao);
		gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
		fixed (QuadVertex* vptr = vertices)
		{
			gl.BufferSubData(
				BufferTargetARB.ArrayBuffer,
				0,
				(nuint)(quadCount * 4 * sizeof(QuadVertex)),
				vptr
			);
		}

		gl.Enable(EnableCap.Blend);
		gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

		gl.DrawElements(
			PrimitiveType.Triangles,
			(uint)(quadCount * 6),
			DrawElementsType.UnsignedInt,
			null
		);
	}


	public void End()
	{
		Flush(null);
		_currentTexture = null;
	}


	public void Destroy()
	{
		gl.DeleteVertexArray(vao);
		gl.DeleteBuffer(vbo);
		gl.DeleteBuffer(ibo);
		gl.DeleteProgram(quadShader.ProgramId);
	}
}

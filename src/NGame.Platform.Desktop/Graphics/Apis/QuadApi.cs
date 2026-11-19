using System.Drawing;
using System.Numerics;
using FontStashSharp.Interfaces;
using Myra;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Rectangle = System.Drawing.Rectangle;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class QuadApi(
	GL gl,
	QuadShader quadShader,
	TextureApi textureApi,
	BufferApi bufferApi,
	int maxQuadsPerBatch,
	Size windowSize,
	Rectangle scissor,
	QuadVertex[] vertices,
	uint vao,
	uint vbo,
	uint ibo
)
{
	private int _quadCount;
	private TextureKey? _currentTexture;
	private TextureFiltering _currentFilter = TextureFiltering.Linear;
	private Size _windowSize = windowSize;
	private Rectangle _scissor = scissor;

	public void Resize(Vector2D<int> vector2D) => _windowSize = vector2D.ToSize();


	public Rectangle GetScissor() => _scissor;


	public void SetScissor(Rectangle scissor)
	{
		_scissor = scissor;
		ApplyScissor();
	}


	private void ApplyScissor() =>
		gl.Scissor(
			_scissor.X,
			_windowSize.Height - (_scissor.Y + _scissor.Height),
			(uint)Math.Max(0, _scissor.Width),
			(uint)Math.Max(0, _scissor.Height)
		);


	public unsafe void PrepareForDrawingQuads(TextureFiltering textureFiltering)
	{
		gl.Enable(EnableCap.ScissorTest);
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

		gl.UseProgram(quadShader.ProgramId);

		gl.UniformMatrix4(
			quadShader.ProjectionLocation,
			1,
			false,
			(float*)&projection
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
		gl.Disable(EnableCap.ScissorTest);
	}


	private void Flush(TextureKey? nextTexture)
	{
		if (_quadCount > 0) DrawTriangles(_currentTexture!, _quadCount);

		_quadCount = 0;
		_currentTexture = nextTexture;
	}


	private unsafe void DrawTriangles(TextureKey texture, int quadCount)
	{
		textureApi.BindTexture(texture.Handle);

		var samplerFilter =
			_currentFilter == TextureFiltering.Linear
				? SamplerFilter.Linear
				: SamplerFilter.Nearest;

		textureApi.SetFilters(texture.Handle, samplerFilter, samplerFilter);


		gl.BindVertexArray(vao);

		bufferApi.UpdateBuffer(BufferTarget.Array, vbo, vertices);

		gl.Enable(EnableCap.Blend);
		gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

		gl.DrawElements(
			PrimitiveType.Triangles,
			(uint)quadCount * 6,
			DrawElementsType.UnsignedInt,
			null
		);
	}


	public void Destroy()
	{
		gl.DeleteVertexArray(vao);
		gl.DeleteBuffer(vbo);
		gl.DeleteBuffer(ibo);
		gl.DeleteProgram(quadShader.ProgramId);
	}
}

using System.Drawing;
using System.Numerics;
using FontStashSharp;
using FontStashSharp.Interfaces;
using Myra;
using Myra.Platform;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Rectangle = System.Drawing.Rectangle;

namespace NGame.Platform.Desktop.Graphics.Gui;



public interface INGameMyraRenderer : IMyraRenderer
{
	void Resize(Vector2D<int> vector2D);
	void Destroy();
}



public class MyraRenderer(
	GL gl,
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
	private int _currentFilter = (int)GLEnum.Linear;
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
		gl.Scissor(
			Scissor.X,
			_windowSize.Height - (Scissor.Y + Scissor.Height),
			(uint)Math.Max(0, Scissor.Width),
			(uint)Math.Max(0, Scissor.Height)
		);


	public void Resize(Vector2D<int> vector2D) => _windowSize = vector2D.ToSize();


	public unsafe void Begin(TextureFiltering textureFiltering)
	{
		gl.Enable(EnableCap.ScissorTest);
		ApplyScissor();

		_currentFilter =
			textureFiltering == TextureFiltering.Linear
				? (int)GLEnum.Linear
				: (int)GLEnum.Nearest;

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
		gl.Disable(EnableCap.ScissorTest);
	}


	private void Flush(GlTexture? nextTexture)
	{
		if (_quadCount > 0) DrawQuads(_currentTexture!, _quadCount);

		_quadCount = 0;
		_currentTexture = nextTexture;
	}


	private unsafe void DrawQuads(GlTexture texture, int quadCount)
	{
		gl.ActiveTexture(TextureUnit.Texture0);
		gl.BindTexture(TextureTarget.Texture2D, texture.Handle);

		gl.TexParameter(
			TextureTarget.Texture2D,
			TextureParameterName.TextureMinFilter,
			_currentFilter
		);

		gl.TexParameter(
			TextureTarget.Texture2D,
			TextureParameterName.TextureMagFilter,
			_currentFilter
		);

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


	public void Destroy()
	{
		gl.DeleteVertexArray(vao);
		gl.DeleteBuffer(vbo);
		gl.DeleteBuffer(ibo);
		gl.DeleteProgram(quadShader.ProgramId);
	}


	public void Dispose()
	{
	}
}

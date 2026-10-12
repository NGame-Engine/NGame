using System.Drawing;
using FontStashSharp.Interfaces;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics.Gui;



public class MyraRendererFactory(
	IView view,
	GL gl,
	ITexture2DManager textureManager,
	QuadShader quadShader
) : IFactory<INGameMyraRenderer>
{
	private const int MaxQuadsPerBatch = 2048;


	public unsafe INGameMyraRenderer Create()
	{
		var silkWindowSize = view.FramebufferSize;
		var windowSize = silkWindowSize.ToSize();

		var scissor = new Rectangle(Point.Empty, windowSize);

		var vertices = new QuadVertex[MaxQuadsPerBatch * 4];

		var indices = new uint[MaxQuadsPerBatch * 6];
		for (int i = 0; i < MaxQuadsPerBatch; i++)
		{
			int v = i * 4, o = i * 6;
			indices[o + 0] = (uint)(v + 0);
			indices[o + 1] = (uint)(v + 1);
			indices[o + 2] = (uint)(v + 2);
			indices[o + 3] = (uint)(v + 2);
			indices[o + 4] = (uint)(v + 1);
			indices[o + 5] = (uint)(v + 3);
		}

		var vao = gl.GenVertexArray();
		var vbo = gl.GenBuffer();
		var ibo = gl.GenBuffer();

		gl.BindVertexArray(vao);

		gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);

		gl.BufferData(
			BufferTargetARB.ArrayBuffer,
			(nuint)(vertices.Length * sizeof(QuadVertex)),
			null,
			BufferUsageARB.DynamicDraw
		);


		gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ibo);
		fixed (uint* indexPointer = indices)
		{
			gl.BufferData(
				BufferTargetARB.ElementArrayBuffer,
				(nuint)(indices.Length * sizeof(uint)),
				indexPointer,
				BufferUsageARB.StaticDraw
			);
		}

		uint stride = (uint)sizeof(QuadVertex);
		gl.EnableVertexAttribArray(0);
		gl.VertexAttribPointer(
			0,
			3,
			VertexAttribPointerType.Float,
			false,
			stride,
			(void*)0
		);

		gl.EnableVertexAttribArray(1);
		gl.VertexAttribPointer(
			1,
			4,
			VertexAttribPointerType.Float,
			false,
			stride,
			(void*)(3 * sizeof(float))
		);

		gl.EnableVertexAttribArray(2);
		gl.VertexAttribPointer(
			2,
			2,
			VertexAttribPointerType.Float,
			false,
			stride,
			(void*)(7 * sizeof(float))
		);

		gl.BindVertexArray(0);


		return new MyraRenderer(
			gl,
			textureManager,
			quadShader,
			MaxQuadsPerBatch,
			windowSize,
			scissor,
			vertices,
			vao,
			vbo,
			ibo
		);
	}
}

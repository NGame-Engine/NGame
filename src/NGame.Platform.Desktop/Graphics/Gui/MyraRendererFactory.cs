using System.Drawing;
using FontStashSharp.Interfaces;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics.Gui;



public class MyraRendererFactory(
	IView view,
	IGraphicsApi graphicsApi,
	ITexture2DManager textureManager,
	QuadShader quadShader
) : IFactory<INGameMyraRenderer>
{
	private const int MaxQuadsPerBatch = 2048;


	public INGameMyraRenderer Create()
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

		var vao = graphicsApi.GenVertexArray();
		graphicsApi.BindVertexArray(vao);

		var vbo = graphicsApi.CreateBuffer(BufferTarget.Array, vertices);


		var ibo = graphicsApi.CreateBuffer(
			BufferTarget.ElementArray, indices, BufferUsage.StaticDraw);

		graphicsApi.UpdateBuffer(BufferTarget.ElementArray, ibo, indices);


		graphicsApi.DefineVertexAttributesF([3, 4, 2]);

		return new MyraRenderer(graphicsApi,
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

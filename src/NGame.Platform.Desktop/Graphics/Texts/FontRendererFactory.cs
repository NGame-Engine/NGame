using FontStashSharp.Interfaces;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Texts;



public class FontRendererFactory(
	GL gl,
	ITexture2DManager textureManager,
	QuadShader quadShader,
	TextureApi textureApi, 
	BufferApi bufferApi
) : IFactory<IFontRenderer>
{
	private const int MaxQuadsPerBatch = 2048;


	public IFontRenderer Create()
	{
		var vao = gl.GenVertexArray();
		gl.BindVertexArray(vao);


		var vertices = new QuadVertex[MaxQuadsPerBatch * 4];
		var vbo = bufferApi.CreateBuffer(BufferTarget.Array, vertices);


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

		var ibo =
			bufferApi.CreateBuffer(
				BufferTarget.ElementArray, indices, BufferUsage.StaticDraw);


		bufferApi.DefineVertexAttributesF([3, 4, 2]);

		return new FontStashRenderer2(
			gl,
			textureManager,
			textureApi,
			bufferApi,
			vertices,
			vao,
			vbo,
			ibo,
			quadShader,
			MaxQuadsPerBatch
		);
	}
}

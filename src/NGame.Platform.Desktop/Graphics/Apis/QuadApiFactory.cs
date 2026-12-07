using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class QuadApiFactory(
	GL gl,
	LowLevelCalls lowLevelCalls,
	QuadShader quadShader
) : IFactory<QuadApi>
{
	private const int MaxQuadsPerBatch = 2048;


	public QuadApi Create()
	{
		var vao = lowLevelCalls.GenVertexArray();
		lowLevelCalls.BindVertexArray(vao);


		var bindingIndex = 0u;
		var vertices = new QuadVertex[MaxQuadsPerBatch * 4];
		var vertexBuffer = GlVertexBuffer.Create(
			lowLevelCalls,
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw,
			vertices,
			bindingIndex
		);

		gl.VertexAttribFormat(
			0u,
			3,
			VertexAttribType.Float,
			false,
			0u
		);

		gl.VertexAttribBinding(0u, bindingIndex);
		gl.EnableVertexAttribArray(0u);

		gl.VertexAttribFormat(
			1u,
			4,
			VertexAttribType.Float,
			false,
			3u * sizeof(float)
		);
		gl.VertexAttribBinding(1u, bindingIndex);
		gl.EnableVertexAttribArray(1u);

		gl.VertexAttribFormat(
			2u,
			2,
			VertexAttribType.Float,
			false,
			7u * sizeof(float)
		);
		gl.VertexAttribBinding(2u, bindingIndex);
		gl.EnableVertexAttribArray(2u);


		var indices = new uint[MaxQuadsPerBatch * 6];
		for (int i = 0; i < MaxQuadsPerBatch; i++)
		{
			var v = i * 4;
			var o = i * 6;
			indices[o + 0] = (uint)(v + 0);
			indices[o + 1] = (uint)(v + 1);
			indices[o + 2] = (uint)(v + 2);
			indices[o + 3] = (uint)(v + 2);
			indices[o + 4] = (uint)(v + 1);
			indices[o + 5] = (uint)(v + 3);
		}

		var indexBuffer = GlBuffer.Create(
			lowLevelCalls,
			BufferTargetARB.ElementArrayBuffer,
			BufferUsageARB.StaticDraw,
			indices
		);


		return new QuadApi(
			lowLevelCalls,
			quadShader,
			MaxQuadsPerBatch,
			vertices,
			vao,
			vertexBuffer,
			indexBuffer
		);
	}
}

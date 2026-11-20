using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Common;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class QuadApiFactory(
	LowLevelCalls lowLevelCalls,
	QuadShader quadShader,
	BufferApi bufferApi
) : IFactory<QuadApi>
{
	private const int MaxQuadsPerBatch = 2048;


	public QuadApi Create()
	{
		var vertices = new QuadVertex[MaxQuadsPerBatch * 4];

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

		var vao = lowLevelCalls.GenVertexArray();
		lowLevelCalls.BindVertexArray(vao);

		var vbo = bufferApi.CreateBuffer(BufferTarget.Array, vertices);


		var ibo = bufferApi.CreateBuffer(
			BufferTarget.ElementArray, indices, BufferUsage.StaticDraw);

		bufferApi.UpdateBuffer(BufferTarget.ElementArray, ibo, indices);

		bufferApi.DefineVertexAttributesF([3, 4, 2]);
		
		var mesh = new Mesh(vao, vbo, ibo);


		return new QuadApi(
			lowLevelCalls,
			quadShader,
			bufferApi,
			MaxQuadsPerBatch,
			vertices,
			mesh
		);
	}
}

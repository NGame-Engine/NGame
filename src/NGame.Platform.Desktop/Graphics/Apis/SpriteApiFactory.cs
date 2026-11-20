using System.Text;
using NGame.Assets;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Sprites;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class SpriteApiFactory(
	GL gl,
	LowLevelCalls lowLevelCalls,
	ShaderApi shaderApi,
	IAssetProvider assetProvider,
	BufferApi bufferApi
) : IFactory<SpriteApi>
{
	public SpriteApi Create()
	{
		var vertexArray = gl.GenVertexArray();
		gl.BindVertexArray(vertexArray);


		var vertexBuffer =
			bufferApi.CreateBuffer(
				BufferTarget.Array,
				[
					0f, 0f, 0f,
					1f, 1f, 0f,
					0f, 1f, 0f,
					1f, 0f, 0f,
				],
				BufferUsage.StaticDraw
			);


		uint[] indices =
		[
			0U, 1U, 2U,
			3U, 1U, 0U
		];

		var elementBuffer =
			bufferApi.CreateBuffer(
				BufferTarget.ElementArray, indices, BufferUsage.StaticDraw);

		bufferApi.DefineVertexAttributesF([3]);


		var vertexAssetId = Guid.Parse("ecff4ed9-4800-445f-9e82-f0a1a1b1c56f");
		var vertexShaderBytes = assetProvider.GetData(vertexAssetId);
		var vertexSource = Encoding.UTF8.GetString(vertexShaderBytes);

		var fragmentAssetId = Guid.Parse("d244aab6-9105-4658-ab92-1e9e8e398946");
		var fragmentShaderBytes = assetProvider.GetData(fragmentAssetId);
		var fragmentSource = Encoding.UTF8.GetString(fragmentShaderBytes);

		var program = shaderApi.CompileShader(vertexSource, fragmentSource);

		var startIndexLocation = shaderApi.GetUniformLocation(program, "startIndex");


		var instancesBuffer =
			bufferApi.CreateBuffer(
				BufferTarget.Storage, Array.Empty<SpriteBufferObject>());


		return new SpriteApi(
			gl,
			lowLevelCalls,
			bufferApi,
			vertexArray,
			vertexBuffer,
			(uint)indices.Length,
			elementBuffer,
			instancesBuffer,
			program,
			startIndexLocation
		);
	}
}

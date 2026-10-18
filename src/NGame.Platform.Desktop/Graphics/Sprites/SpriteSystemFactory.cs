using System.Text;
using NGame.Assets;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpriteSystemFactory(
	IEcs ecs,
	IGraphicsApi graphicsApi,
	IAssetProvider assetProvider,
	TextureRegistry textureRegistry
) : IFactory<SpriteSystem>
{
	public SpriteSystem Create()
	{
		var vertexArray = graphicsApi.GenVertexArray();
		graphicsApi.BindVertexArray(vertexArray);


		var vertexBuffer =
			graphicsApi.CreateBuffer(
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
			graphicsApi.CreateBuffer(
				BufferTarget.ElementArray, indices, BufferUsage.StaticDraw);


		var vertexAssetId = Guid.Parse("ecff4ed9-4800-445f-9e82-f0a1a1b1c56f");
		var vertexShaderBytes = assetProvider.GetData(vertexAssetId);
		var vertexSource = Encoding.UTF8.GetString(vertexShaderBytes);

		var fragmentAssetId = Guid.Parse("d244aab6-9105-4658-ab92-1e9e8e398946");
		var fragmentShaderBytes = assetProvider.GetData(fragmentAssetId);
		var fragmentSource = Encoding.UTF8.GetString(fragmentShaderBytes);

		var program = graphicsApi.CompileShader(vertexSource, fragmentSource);

		var startIndexLocation = graphicsApi.GetUniformLocation(program, "startIndex");


		graphicsApi.DefineVertexAttributesF([3]);


		var instancesBuffer =
			graphicsApi.CreateBuffer(
				BufferTarget.Storage, Array.Empty<SpriteBufferObject>());


		return new SpriteSystem(
			ecs,
			graphicsApi,
			vertexArray,
			vertexBuffer,
			(uint)indices.Length,
			elementBuffer,
			instancesBuffer,
			program,
			startIndexLocation,
			textureRegistry
		);
	}
}

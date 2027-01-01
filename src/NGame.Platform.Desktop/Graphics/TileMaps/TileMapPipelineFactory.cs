using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal class TileMapPipelineFactory(
	LowLevelCalls lowLevelCalls,
	ShaderApi shaderApi,
	IEcs ecs,
	TileMapInstanceFactory tileMapInstanceFactory,
	GlobalDataBuffer globalDataBuffer
) : IFactory<TileMapPipeline>
{
	public TileMapPipeline Create()
	{
		var vertexSource = Resources.VertexShader.GetUtf8String();
		var fragmentSource = Resources.FragmentShader.GetUtf8String();
		var program = shaderApi.CompileShader(vertexSource, fragmentSource);

		return new TileMapPipeline(
			lowLevelCalls,
			program,
			ecs,
			tileMapInstanceFactory,
			globalDataBuffer
		);
	}
}

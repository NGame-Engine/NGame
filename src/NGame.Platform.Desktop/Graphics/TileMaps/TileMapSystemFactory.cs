using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal class TileMapSystemFactory(
	LowLevelCalls lowLevelCalls,
	ShaderApi shaderApi,
	IEcs ecs,
	TileMapInstanceFactory tileMapInstanceFactory,
	DrawTileMapsQuery drawTileMapsQuery
) : IFactory<TileMapSystem>
{
	public TileMapSystem Create()
	{
		var vertexSource = Resources.VertexShader.GetUtf8String();
		var fragmentSource = Resources.FragmentShader.GetUtf8String();
		var program = shaderApi.CompileShader(vertexSource, fragmentSource);

		return new TileMapSystem(
			lowLevelCalls,
			program,
			ecs,
			tileMapInstanceFactory,
			drawTileMapsQuery
		);
	}
}

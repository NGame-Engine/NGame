using NGame.Engine.Prefabs.StartupScenes;
using NGameEditor.Backend.Configurations;
using NGameEditor.Backend.Files;
using NGameEditor.Bridge.Results;

namespace NGameEditor.Backend.Scenes.SceneStates;



public interface IStartSceneLoader
{
	Result<BackendScene> GetStartScene();
}

[Obsolete]
internal class StartSceneLoader(
	IGameConfigurationService gameConfigurationService,
	IAssetFileWatcher assetFileWatcher,
	SceneFileReader sceneFileReader
)
	: IStartSceneLoader
{
	public Result<BackendScene> GetStartScene() =>
		gameConfigurationService
			.GetSection<SceneAssetsConfiguration>(SceneAssetsConfiguration.JsonElementName)
			.Then(x => assetFileWatcher.GetById(x.StartScene))
			.Then(x => x.FilePath.ToAbsoluteFilePath())
			.Then(sceneFileReader.ReadSceneFile);
}

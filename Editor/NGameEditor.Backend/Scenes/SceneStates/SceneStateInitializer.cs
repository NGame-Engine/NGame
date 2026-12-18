using Microsoft.Extensions.Logging;
using NGame.Engine;

namespace NGameEditor.Backend.Scenes.SceneStates;



public class SceneStateInitializer(
	ILastOpenedSceneLoader lastOpenedSceneLoader,
	IStartSceneLoader startSceneLoader,
	ILogger<SceneStateInitializer> logger,
	ISceneState sceneState
) : IBackendStartListener
{
	public int Priority => 1000;


	public void OnBackendStarted()
	{
		var backendScene = GetBackendScene();

		sceneState.SetLoadedScene(backendScene);
	}


	private BackendScene GetBackendScene()
	{
		var lastOpenedSceneResult = lastOpenedSceneLoader.GetLastOpenedScene();
		if (lastOpenedSceneResult.TryGetValue(out var lastOpenedScene))
		{
			return lastOpenedScene;
		}

		logger.LogInformation("{Error}", lastOpenedSceneResult.CombineErrorTitles());

		var startSceneResult = startSceneLoader.GetStartScene();

		if (startSceneResult.TryGetValue(out var startScene))
		{
			return startScene;
		}

		var newScene =
			new BackendScene(
				null,
				new Prefab
				{
					Id = Guid.NewGuid()
				}
			);

		return newScene;
	}
}

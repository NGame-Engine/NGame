using NGame.Engine;

namespace NGameEditor.Backend.Scenes.SceneStates;



public interface ISceneState
{
	BackendScene LoadedBackendScene { get; }

	void SetLoadedScene(BackendScene backendSceneDescription);
}



public class SceneState : ISceneState
{
	public BackendScene LoadedBackendScene { get; private set; } = new(null, new Prefab());


	public void SetLoadedScene(BackendScene backendSceneDescription)
	{
		LoadedBackendScene = backendSceneDescription;
	}
}

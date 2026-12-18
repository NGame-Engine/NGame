using NGame.Engine;
using Singulink.IO;

namespace NGameEditor.Backend.Scenes.SceneStates;



public class BackendScene(IAbsoluteFilePath? filePath, Prefab sceneAsset)
{
	public IAbsoluteFilePath? FilePath { get; } = filePath;
	public Prefab SceneAsset { get; } = sceneAsset;
}

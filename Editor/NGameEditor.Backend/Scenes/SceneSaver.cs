using System.Text.Json;
using NGameEditor.Backend.Scenes.SceneStates;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Shared;

namespace NGameEditor.Backend.Scenes;



public interface ISceneSaver
{
	Result SaveCurrentScene();
}

[Obsolete]
public class SceneSaver(
	ISceneState sceneState,
	SceneSerializerOptionsFactory sceneSerializerOptionsFactory
) : ISceneSaver
{
	public Result SaveCurrentScene()
	{
		var sceneAsset = sceneState.LoadedBackendScene.SceneAsset;

		var hasUnrecognizedComponents =
			sceneAsset
				.Children
				.Any(x =>
					x
						.Components
						.Any(c => c.GetType() == typeof(object))
				);

		if (hasUnrecognizedComponents)
		{
			return Result.Error(
				"Unrecognized components found",
				"The scene has entities with components which are not recognized." +
				Environment.NewLine +
				"Fix the entities marked with 🚫, or remove them from the scene before saving."
			);
		}


		var filePath = sceneState.LoadedBackendScene.FilePath;
		if (filePath == null)
		{
			return Result.Error("No scene save dialog");
		}


		var options = sceneSerializerOptionsFactory.Create();
		options.WriteIndented = true;

		var json = JsonSerializer.Serialize(sceneAsset, options);


		FileHelper.SaveFileContentViaIntermediate(json, filePath.PathExport);

		return Result.Success();
	}
}

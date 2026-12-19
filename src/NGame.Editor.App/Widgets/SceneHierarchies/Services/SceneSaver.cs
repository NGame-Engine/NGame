using Microsoft.Extensions.Logging;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Widgets.SceneHierarchies.State;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public interface ISceneSaver
{
	void SaveCurrentScene();
}



public class SceneSaver(
	SceneState sceneState,
	IEditorLogger editorLogger,
	ILogger<SceneSaver> logger
) : ISceneSaver
{
	public void SaveCurrentScene()
	{
		var document = sceneState.Document?.Document;
		if (document == null)
		{
			editorLogger.LogError("No scene open", "Open a prefab asset before saving.");
			return;
		}

		var saveResult = document.Save();
		if (saveResult.IsError)
		{
			editorLogger.Log(saveResult.Errors);
			return;
		}

		logger.LogInformation("Scene saved to {Path}", document.Source.FilePath);
	}
}

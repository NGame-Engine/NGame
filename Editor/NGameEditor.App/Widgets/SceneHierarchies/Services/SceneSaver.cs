using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.Progress.Data;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Core.Results;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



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

		document
			.Save()
			.Then(() => logger.LogInformation("Scene saved to {Path}", document.Source.FilePath))
			.IfError(editorLogger.Log);
	}
}

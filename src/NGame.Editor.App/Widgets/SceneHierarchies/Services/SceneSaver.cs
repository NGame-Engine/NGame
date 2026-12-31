using ErrorOr;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Persistence;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public interface ISceneSaver
{
	Task<ErrorOr<Success>> SaveCurrentSceneAsync();
}



public class SceneSaver(
	SceneState sceneState,
	IEditorHistory history,
	IDocumentPersistence persistence,
	IEditorLogger editorLogger,
	ILogger<SceneSaver> logger
) : ISceneSaver
{
	public async Task<ErrorOr<Success>> SaveCurrentSceneAsync()
	{
		var document = sceneState.Document?.Document;
		if (document == null)
		{
			editorLogger.LogError("No scene open", "Open a prefab asset before saving.");
			return Error.Failure("No scene open", "Open a prefab asset before saving.");
		}

		history.FlushPending();
		var result = await persistence.SaveAsync(document);

		if (result.IsError)
		{
			editorLogger.Log(result.Errors);
			return result;
		}

		logger.LogInformation("Scene saved to {Path}", document.Source.FilePath);
		return result;
	}
}

using System;
using ErrorOr;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Prefabs;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public class PrefabFileOpener(
	ISolutionSessionProvider sessionProvider,
	SceneState sceneState,
	IEditorLogger editorLogger,
	ILogger<PrefabFileOpener> logger
) : IAssetFileOpener
{
	public event Action<PrefabDocument>? SceneUpdated;


	public void Open(AssetFile file)
	{
		var session = sessionProvider.Current;
		if (session == null)
		{
			editorLogger.LogError(
				"Unable to open prefab",
				"The project is not loaded yet."
			);
			return;
		}

		AssetDocument
			.Open(file)
			.Then(x => new PrefabDocument(x, session.Types, session.JsonOptions))
			.ThenEnsure(x => EnsureValid(x, file))
			.ThenDo(sceneState.Load)
			.ThenDo(x =>
				logger.LogInformation(
					"Opened prefab {Name} with {Count} entities",
					x.Name,
					x.Entities.Count
				)
			)
			.ThenDo(x => SceneUpdated?.Invoke(x))
			.ElseDo(editorLogger.Log);
	}


	private ErrorOr<PrefabDocument> EnsureValid(PrefabDocument document, AssetFile file)
	{
		var validation = document.Validate();

		if (validation.IsError) return validation.Errors;

		foreach (var entity in validation.Value)
		{
			editorLogger.LogWarning(
				"Entity without an id",
				$"The entity '{entity.Name}' in '{file.FilePath}' had no id and was given '{entity.Id}'. Save the prefab to keep it."
			);
		}

		return document;
	}
}

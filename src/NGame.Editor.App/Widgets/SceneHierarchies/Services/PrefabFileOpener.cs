using System;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Results;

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

		var result = AssetDocument.Open(file);
		if (!result.TryGetValue(out var document))
		{
			result.IfError(editorLogger.Log);
			return;
		}

		var prefab = new PrefabDocument(document, session.Types, session.JsonOptions);

		sceneState.Load(prefab);
		logger.LogInformation("Opened prefab {Name} with {Count} entities", prefab.Name, prefab.Entities.Count);

		SceneUpdated?.Invoke(prefab);
	}
}

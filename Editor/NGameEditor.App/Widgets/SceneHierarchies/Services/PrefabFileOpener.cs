using System;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Projects;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using NGameEditor.App.Widgets.Progress.Data;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Core.Assets;
using NGameEditor.Core.Prefabs;
using NGameEditor.Core.Results;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



public class PrefabFileOpener(
	IProjectSessionProvider sessionProvider,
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

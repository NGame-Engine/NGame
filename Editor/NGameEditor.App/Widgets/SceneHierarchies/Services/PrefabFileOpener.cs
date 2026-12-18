using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NGame.Engine;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using NGameEditor.App.Widgets.Progress.Data;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using Singulink.IO;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



public class PrefabFileOpener(
	ILogger<FileBrowserService> logger,
	IEditorLogger editorLogger,
	SceneState sceneState
) : IAssetFileOpener
{
	public event Action<Prefab>? SceneUpdated;


	public async Task Open(FileStream fileStream, IAbsoluteFilePath filePath)
	{
		var prefab = await JsonSerializer.DeserializeAsync<Prefab>(fileStream);

		var duplicateIds =
			prefab!
				.Children
				.GroupBy(x => x.Id)
				.Where(x => x.Count() > 1)
				.Select(x => x.Key)
				.ToList();

		if (duplicateIds.Any())
		{
			var duplicateIdString = string.Join(", ", duplicateIds);
			editorLogger.LogError(
				$"Duplicate entity IDs {duplicateIdString}",
				$"Found in file {filePath.PathDisplay}"
			);
			return;
		}

		sceneState.RemoveAllEntities();

		var entityNodeViewModels =
			prefab
				.Children
				.Select(x =>
					new EntityState(
						x.Id,
						x.Name,
						[]
					)
				)
				.ToList();

		foreach (var entityNodeViewModel in entityNodeViewModels)
		{
			sceneState.SceneEntities.Add(entityNodeViewModel);
		}

		logger.LogInformation("Amount of entities: {0}", entityNodeViewModels.Count);

		SceneUpdated?.Invoke(prefab);
	}
}

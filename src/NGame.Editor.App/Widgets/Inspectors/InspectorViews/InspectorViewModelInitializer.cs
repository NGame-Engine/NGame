using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.App.Widgets.SceneHierarchies.Views;
using NGame.Editor.Core.History;

namespace NGame.Editor.App.Widgets.Inspectors.InspectorViews;



public class InspectorViewModelInitializer(
	InspectorViewModel inspectorViewModel,
	SelectedEntitiesState selectedEntitiesState,
	HierarchyViewModel hierarchyViewModel,
	IInspectorComponentViewModelMapper inspectorComponentViewModelMapper,
	DirectoryContentViewModel directoryContentViewModel,
	IAssetInspectorMapper assetInspectorMapper,
	SceneState sceneState,
	IEditorHistory history,
	IEditorMutations mutations
)
{
	private bool _isChangingSelection;


	public void Initialize()
	{
		selectedEntitiesState
			.SelectedEntities
			.ToObservableChangeSet()
			.ToCollection()
			.Subscribe(SetEntity);

		directoryContentViewModel
			.SelectedItems
			.ToObservableChangeSet()
			.ToCollection()
			.Subscribe(SetDirectoryContentItems);


		inspectorViewModel
			.WhenAnyValue(x => x.Title)
			.Throttle(TimeSpan.FromMilliseconds(100))
			.Where(_ => inspectorViewModel.CanEditTitle)
			.ObserveOn(UiThreadScheduler.Capture())
			.Do(x => inspectorViewModel.UpdateTitle?.Invoke(x))
			.Subscribe();

		inspectorViewModel
			.WhenAnyValue(x => x.Title)
			.Skip(1)
			.Throttle(TimeSpan.FromMilliseconds(500))
			.Where(_ => inspectorViewModel.CanEditTitle)
			.ObserveOn(UiThreadScheduler.Capture())
			.Subscribe(_ => history.FlushPending());

		sceneState.SceneChanged += PruneSelection;
		sceneState.ComponentsChanged += RefreshInspector;
		history.Navigated += _ => RefreshInspector();
	}


	private void ClearCustomEditors()
	{
		foreach (var editor in inspectorViewModel.CustomEditors) editor.Dispose();
		inspectorViewModel.CustomEditors.Clear();
	}


	private void SetEntity(IReadOnlyCollection<EntityState> selectedEntities)
	{
		if (_isChangingSelection) return;

		_isChangingSelection = true;
		try
		{
			if (selectedEntities.Count > 0)
			{
				history.FlushPending();
				directoryContentViewModel.SelectedItems.Clear();
			}

			ShowEntity(selectedEntities);
		}
		finally
		{
			_isChangingSelection = false;
		}
	}


	private void SetDirectoryContentItems(
		IReadOnlyCollection<DirectoryContentItemViewModel> selectedContentItems
	)
	{
		if (_isChangingSelection) return;

		var files = selectedContentItems.Where(x => !x.IsFolder).ToArray();
		if (files.Length == 0) return;

		_isChangingSelection = true;
		try
		{
			history.FlushPending();
			hierarchyViewModel.SelectedEntities.Clear();

			ShowDirectoryContentItem(files);
		}
		finally
		{
			_isChangingSelection = false;
		}
	}


	private void ShowEntity(IReadOnlyCollection<EntityState> selectedEntities)
	{
		inspectorViewModel.Icon = "♟️";

		inspectorViewModel.UpdateTitle = null;
		ClearCustomEditors();

		if (selectedEntities.Count == 0)
		{
			inspectorViewModel.Title = "No entity selected";
			return;
		}

		if (selectedEntities.Count > 1)
		{
			inspectorViewModel.Title = "Multiple entities selected";
			return;
		}


		var entity = selectedEntities.First();

		inspectorViewModel.Title = entity.Name;
		inspectorViewModel.UpdateTitle = x =>
		{
			var document = sceneState.Document;
			if (document != null)
			{
				mutations.SetEntityName(
					document,
					entity.Id,
					x,
					$"rename|{document.Document.Source.FilePath}|{entity.Id}"
				);
				return;
			}

			entity.Entity.Name = x;
		};

		inspectorViewModel.CustomEditors.AddRange(inspectorComponentViewModelMapper.Map(entity));
	}


	private void ShowDirectoryContentItem(
		IReadOnlyCollection<DirectoryContentItemViewModel> selectedFiles
	)
	{
		inspectorViewModel.Icon = "📄";

		inspectorViewModel.UpdateTitle = null;
		ClearCustomEditors();

		if (selectedFiles.Count > 1)
		{
			inspectorViewModel.Title = "Multiple files selected";
			return;
		}


		var file = selectedFiles.First();

		inspectorViewModel.Title = file.DisplayName;
		inspectorViewModel.CustomEditors.AddRange(assetInspectorMapper.Map(file));
	}


	private void RefreshInspector()
	{
		if (selectedEntitiesState.SelectedEntities.Count > 0)
		{
			ShowEntity(selectedEntitiesState.SelectedEntities.ToArray());
			return;
		}

		var files = directoryContentViewModel
			.SelectedItems
			.Where(x => !x.IsFolder)
			.ToArray();

		if (files.Length > 0) ShowDirectoryContentItem(files);
	}


	private void PruneSelection()
	{
		var invalid = selectedEntitiesState
			.SelectedEntities
			.Where(x => !sceneState.ContainsEntity(x.Id))
			.ToArray();

		foreach (var entity in invalid)
		{
			selectedEntitiesState.SelectedEntities.Remove(entity);
		}

		var invalidNodes = hierarchyViewModel
			.SelectedEntities
			.Where(x => !sceneState.ContainsEntity(x.Id))
			.ToArray();

		foreach (var node in invalidNodes)
		{
			hierarchyViewModel.SelectedEntities.Remove(node);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.InspectorViews;



public class InspectorViewModelInitializer(
	InspectorViewModel inspectorViewModel,
	SelectedEntitiesState selectedEntitiesState,
	IInspectorComponentViewModelMapper inspectorComponentViewModelMapper,
	DirectoryContentViewModel directoryContentViewModel,
	IAssetInspectorMapper assetInspectorMapper
)
{
	public void Initialize()
	{
		selectedEntitiesState
			.SelectedEntities
			.ToObservableChangeSet()
			.ToCollection()
			.Do(SetEntity)
			.Subscribe();

		directoryContentViewModel
			.SelectedItems
			.ToObservableChangeSet()
			.ToCollection()
			.Where(x => x.Any(i => i.IsFolder == false))
			.Do(SetDirectoryContentItem)
			.Subscribe();


		inspectorViewModel
			.WhenAnyValue(x => x.UpdateTitle)
			.Do(x => inspectorViewModel.CanEditTitle = x != null)
			.Subscribe();

		inspectorViewModel
			.WhenAnyValue(x => x.Title)
			.Throttle(TimeSpan.FromMilliseconds(100))
			.Where(_ => inspectorViewModel.CanEditTitle)
			.ObserveOn(UiThreadScheduler.Capture())
			.Do(x => inspectorViewModel.UpdateTitle?.Invoke(x))
			.Subscribe();
	}


	private void SetEntity(IReadOnlyCollection<EntityState> selectedEntities)
	{
		inspectorViewModel.Icon = "♟️";

		inspectorViewModel.UpdateTitle = null;
		inspectorViewModel.CustomEditors.Clear();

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
		inspectorViewModel.UpdateTitle = x => entity.Entity.Name = x;

		inspectorViewModel.CustomEditors.AddRange(inspectorComponentViewModelMapper.Map(entity));
	}


	private void SetDirectoryContentItem(
		IReadOnlyCollection<DirectoryContentItemViewModel> selectedContentItems
	)
	{
		inspectorViewModel.Icon = "📄";

		inspectorViewModel.UpdateTitle = null;
		inspectorViewModel.CustomEditors.Clear();

		if (selectedContentItems.Count == 0)
		{
			inspectorViewModel.Title = "No file selected";
			return;
		}

		if (selectedContentItems.Count > 1)
		{
			inspectorViewModel.Title = "Multiple files selected";
			return;
		}


		var file = selectedContentItems.First();

		inspectorViewModel.Title = file.DisplayName;
		inspectorViewModel.CustomEditors.AddRange(assetInspectorMapper.Map(file));
	}
}

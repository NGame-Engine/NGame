using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using NGameEditor.App.Widgets.FileBrowsers.Views;
using NGameEditor.App.Widgets.Inspectors.Services;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Bridge;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Results;
using ReactiveUI;

namespace NGameEditor.App.Widgets.Inspectors.InspectorViews;



public class InspectorViewModelInitializer(
	InspectorViewModel inspectorViewModel,
	SelectedEntitiesState selectedEntitiesState,
	IInspectorComponentViewModelMapper inspectorComponentViewModelMapper,
	IClientRunner<IBackendApi> clientRunner,
	ILogger<InspectorViewModelInitializer> logger,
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
			.Where(x =>
				x.Any(i => i.IsFolder == false)
			)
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
			.ObserveOn(RxApp.MainThreadScheduler)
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

		inspectorViewModel.UpdateTitle = x =>
			clientRunner
				.GetClientService()
				.Then(api => api.SetEntityName(entity.Id, x))
				.IfError(logger.Log);

		var componentEditors = inspectorComponentViewModelMapper.Map(entity);
		inspectorViewModel.CustomEditors.AddRange(componentEditors);
	}


	private void SetDirectoryContentItem(
		IReadOnlyCollection<DirectoryContentItemViewModel> selectedContentItems
	)
	{
		inspectorViewModel.Icon = "📄";

		inspectorViewModel.UpdateTitle = null;
		inspectorViewModel.CustomEditors.Clear();

		if (selectedContentItems.Count > 1)
		{
			inspectorViewModel.Title = "Multiple files selected";
			return;
		}


		var file = selectedContentItems.First();

		inspectorViewModel.Title = file.DisplayName;

		var componentEditors = assetInspectorMapper.Map(file);
		inspectorViewModel.CustomEditors.AddRange(componentEditors);
	}
}

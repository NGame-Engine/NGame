using System;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Windows.ObjectSelector.State;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectSelectorWindows;



public class ObjectSelectorInitializer(
	ObjectSelectorViewModel objectSelectorViewModel,
	ObjectSelectionState objectSelectionState,
	IObjectViewModelMapper objectViewModelMapper
)
{
	public void Initialize()
	{
		var observablePredicate =
			objectSelectorViewModel
				.WhenAnyValue(viewModel => viewModel.SearchFilter)
				.Select<string, Func<SelectableObjectState, bool>>(searchFilter =>
					entity => IsMatchingFilter(entity, searchFilter)
				);

		objectSelectionState
			.AvailableObjects
			.ToObservableChangeSet()
			.Filter(observablePredicate)
			.Transform(objectViewModelMapper.Map)
			.Bind(objectSelectorViewModel.FilteredObjects)
			.Subscribe();


		objectSelectorViewModel
			.SelectedObjects
			.ToObservableChangeSet()
			.Transform(x =>
				objectSelectionState
					.AvailableObjects
					.First(state => state.Id == x.Id)
			)
			.Bind(objectSelectionState.SelectedObjects)
			.Subscribe();
	}


	private static bool IsMatchingFilter(SelectableObjectState selectableObjectState, string searchFilter) =>
		string.IsNullOrWhiteSpace(searchFilter) ||
		selectableObjectState.Name.Contains(searchFilter, StringComparison.OrdinalIgnoreCase);
}

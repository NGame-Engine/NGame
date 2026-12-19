using System;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Views;



public class HierarchyViewInitializer(
	HierarchyViewModel hierarchyViewModel,
	IEntityCreator entityCreator,
	SceneState sceneState,
	SelectedEntitiesState selectedEntitiesState,
	IEntityNodeViewModelMapper entityNodeViewModelMapper
)
{
	public void Initialize()
	{
		var observablePredicate =
			hierarchyViewModel
				.WhenAnyValue(viewModel => viewModel.SearchFilter)
				.Select<string, Func<EntityState, bool>>(searchFilter =>
					entity => IsMatchingFilter(entity, searchFilter)
				);


		sceneState
			.SceneEntities
			.ToObservableChangeSet()
			.Filter(observablePredicate)
			.Transform(entityNodeViewModelMapper.Map)
			.DisposeMany()
			.Bind(hierarchyViewModel.SearchResults)
			.Subscribe();


		hierarchyViewModel
			.SelectedEntities
			.ToObservableChangeSet()
			.Transform(x => x.EntityState)
			.Bind(selectedEntitiesState.SelectedEntities)
			.Subscribe();


		hierarchyViewModel.AddEntity = ReactiveCommand.Create(() => entityCreator.CreateEntity(null));
	}


	private static bool IsMatchingFilter(EntityState entityState, string searchFilter) =>
		string.IsNullOrWhiteSpace(searchFilter) ||
		entityState.Name.Contains(searchFilter, StringComparison.OrdinalIgnoreCase);
}

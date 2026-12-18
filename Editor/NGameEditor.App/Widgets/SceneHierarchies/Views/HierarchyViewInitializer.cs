using System;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.Views;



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
			.Bind(hierarchyViewModel.SearchResults)
			.Subscribe();


		hierarchyViewModel
			.SelectedEntities
			.ToObservableChangeSet()
			.Transform(x =>
				sceneState
					.SceneEntities
					.FindCollectionWithEntity(x.Id)!
					.First(entity => entity.Id == x.Id)
			)
			.Bind(selectedEntitiesState.SelectedEntities)
			.Subscribe();


		hierarchyViewModel.AddEntity = ReactiveCommand.Create(() => entityCreator.CreateEntity(null));
	}


	private static bool IsMatchingFilter(EntityState entityState, string searchFilter) =>
		string.IsNullOrWhiteSpace(searchFilter) ||
		entityState.Name.Contains(searchFilter, StringComparison.OrdinalIgnoreCase);
}

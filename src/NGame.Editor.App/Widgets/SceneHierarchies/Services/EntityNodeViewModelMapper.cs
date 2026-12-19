using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.App.Widgets.SceneHierarchies.Views;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public interface IEntityNodeViewModelMapper
{
	EntityNodeViewModel Map(EntityState entityState);
}



public class EntityNodeViewModelMapper(
	IEntityCreator entityCreator,
	IAddComponentMenuEntryFactory addComponentMenuEntryFactory
)
	: IEntityNodeViewModelMapper
{
	public EntityNodeViewModel Map(EntityState entityState)
	{
		var entityNodeViewModel = new EntityNodeViewModel(entityState);

		entityNodeViewModel.Disposables.Add(
			entityState.Children
				.ToObservableChangeSet()
				.Transform(Map)
				.DisposeMany()
				.Bind(entityNodeViewModel.Children)
				.Subscribe()
		);

		entityNodeViewModel.ContextMenu.Children.AddRange(CreateContextMenuEntries(entityState));

		return entityNodeViewModel;
	}


	private IEnumerable<MenuEntryViewModel> CreateContextMenuEntries(EntityState entityState)
	{
		return
		[
			new MenuEntryViewModel(
				"Add child",
				ReactiveCommand.Create(() => entityCreator.CreateEntity(entityState))
			),
			new MenuEntryViewModel(
				"Delete",
				ReactiveCommand.Create(entityState.Entity.Remove)
			),
			new MenuEntryViewModel(
				"Add component",
				addComponentMenuEntryFactory.Create(entityState)
			)
		];
	}
}

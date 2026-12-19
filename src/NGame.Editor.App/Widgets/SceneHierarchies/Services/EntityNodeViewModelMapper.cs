using System.Collections.Generic;
using System.Linq;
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

		entityNodeViewModel.Children.AddRange(entityState.Children.Select(Map));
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

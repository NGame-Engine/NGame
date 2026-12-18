using System.Collections.Generic;
using System.Linq;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.Projects;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public interface IAddComponentMenuEntryFactory
{
	IEnumerable<MenuEntryViewModel> Create(EntityState entityState);
}



public class AddComponentMenuEntryFactory(
	ISolutionSessionProvider sessionProvider
) : IAddComponentMenuEntryFactory
{
	public IEnumerable<MenuEntryViewModel> Create(EntityState entityState) =>
		sessionProvider.Current?.Types.ComponentTypes
			.Select(definition => CreateAddComponentMenuEntry(entityState, definition))
		?? [];


	private static MenuEntryViewModel CreateAddComponentMenuEntry(
		EntityState entityState,
		ComponentTypeInfo definition
	) =>
		new(
			definition.Name,
			ReactiveCommand.Create(() => entityState.Entity.AddComponent(definition.Discriminator))
		);
}

using System.Collections.Generic;
using System.Linq;
using NGameEditor.App.Projects;
using NGameEditor.App.Widgets.ContextMenus.Views;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Core.Projects;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



public interface IAddComponentMenuEntryFactory
{
	IEnumerable<MenuEntryViewModel> Create(EntityState entityState);
}



public class AddComponentMenuEntryFactory(
	IProjectSessionProvider sessionProvider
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

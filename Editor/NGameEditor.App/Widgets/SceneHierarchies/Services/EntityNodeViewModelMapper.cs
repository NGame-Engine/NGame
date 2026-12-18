using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.ContextMenus.Views;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.App.Widgets.SceneHierarchies.Views;
using NGameEditor.Bridge;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Results;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



public interface IEntityNodeViewModelMapper
{
	EntityNodeViewModel Map(EntityState entityState);
}



public class EntityNodeViewModelMapper(
	IEntityCreator entityCreator,
	IAddComponentMenuEntryFactory addComponentMenuEntryFactory,
	IClientRunner<IBackendApi> clientRunner,
	SceneState sceneState,
	ILogger<EntityNodeViewModelMapper> logger
)
	: IEntityNodeViewModelMapper
{
	public EntityNodeViewModel Map(EntityState entityState)
	{
		var entityNodeViewModel =
			new EntityNodeViewModel(
				entityState.Id,
				entityState.Name,
				entityState.Components.All(x => x.IsRecognized)
			);

		entityNodeViewModel
			.ContextMenu
			.Children
			.AddRange(CreateContextMenuEntries(entityState));


		return entityNodeViewModel;
	}


	private IEnumerable<MenuEntryViewModel> CreateContextMenuEntries(EntityState entityState)
	{
		return
		[
			new MenuEntryViewModel(
				"Add child",
				ReactiveCommand.Create(() =>
					entityCreator.CreateEntity(entityState))
			),
			new MenuEntryViewModel(
				"Delete",
				ReactiveCommand.Create(() =>
					clientRunner
						.GetClientService()
						.Then(x => x.RemoveEntity(entityState.Id))
						.Then(() =>
							sceneState
								.SceneEntities
								.FindCollectionWithEntity(entityState.Id)!
								.Remove(entityState)
						)
						.IfError(logger.Log)
				)
			),
			new MenuEntryViewModel(
				"Add component",
				addComponentMenuEntryFactory.Create(entityState)
			)
		];
	}
}

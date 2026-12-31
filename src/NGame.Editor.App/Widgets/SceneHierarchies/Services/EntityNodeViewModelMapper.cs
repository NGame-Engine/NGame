using DynamicData;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.App.Widgets.SceneHierarchies.Views;
using NGame.Editor.Core.History;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public interface IEntityNodeViewModelMapper
{
	EntityNodeViewModel Map(EntityState entityState);
}



public class EntityNodeViewModelMapper(
	IEntityCreator entityCreator,
	IAddComponentMenuEntryFactory addComponentMenuEntryFactory,
	SceneState sceneState,
	IEditorMutations mutations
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
				ReactiveCommand.Create(() =>
				{
					var document = sceneState.Document;
					if (document == null) return;

					mutations.RemoveEntity(document, entityState.Id);
				})
			),
			new MenuEntryViewModel(
				"Add component",
				addComponentMenuEntryFactory.Create(entityState)
			),
		];
	}
}

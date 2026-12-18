using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.State;



public class SelectedEntitiesState : ReactiveObject
{
	public ObservableCollectionExtended<EntityState> SelectedEntities { get; } = [];
}

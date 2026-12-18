using DynamicData.Binding;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.State;



public class SelectedEntitiesState : ReactiveObject
{
	public ObservableCollectionExtended<EntityState> SelectedEntities { get; } = [];
}

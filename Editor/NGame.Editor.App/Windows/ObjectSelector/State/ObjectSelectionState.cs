using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ObjectSelector.State;



public class ObjectSelectionState : ReactiveObject
{
	public ObservableCollectionExtended<SelectableObjectState> AvailableObjects { get; } = [];
	public ObservableCollectionExtended<SelectableObjectState> SelectedObjects { get; } = [];
}

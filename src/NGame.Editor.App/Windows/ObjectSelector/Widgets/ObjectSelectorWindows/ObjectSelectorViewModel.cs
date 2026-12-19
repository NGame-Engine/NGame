using DynamicData.Binding;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectViews;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.SelectedObjectViews;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectSelectorWindows;



public class ObjectSelectorViewModel(
	SelectedObjectViewModel selectedObject
) : ReactiveObject
{
	public string SearchFilter { get; set; } = "";
	public ObservableCollectionExtended<ObjectViewModel> FilteredObjects { get; } = [];
	public ObservableCollectionExtended<ObjectViewModel> SelectedObjects { get; } = [];
	public SelectedObjectViewModel SelectedObject { get; set; } = selectedObject;
}

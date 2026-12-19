using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress.ListWindow;



public class ProgressListViewModel : ReactiveObject
{
	public ObservableCollectionExtended<ProgressViewModel> Entries { get; } = [];
}

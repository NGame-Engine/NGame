using DynamicData.Binding;
using ReactiveUI;

namespace NGameEditor.App.Widgets.Progress.ListWindow;



public class ProgressListViewModel : ReactiveObject
{
	public ObservableCollectionExtended<ProgressViewModel> Entries { get; } = [];
}

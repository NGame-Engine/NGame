using System.Collections.ObjectModel;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress.ListWindow;



public class ProgressListViewModel(ReadOnlyObservableCollection<ProgressViewModel> entries) : ReactiveObject
{
	public ReadOnlyObservableCollection<ProgressViewModel> Entries { get; } = entries;
}

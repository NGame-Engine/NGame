using System.Collections.ObjectModel;
using DynamicData;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.SolutionHistoryViews;



public class SolutionHistoryViewModel : ReactiveObject
{
	public ObservableCollection<HistoryEntryViewModel> SolutionUsages { get; } = [];


	public HistoryEntryViewModel? SelectedEntry
	{
		get;
		set
		{
			this.RaiseAndSetIfChanged(ref field, value);
			value?.OpenSolution();
		}
	}


	public void SetHistoryEntries(IEnumerable<HistoryEntryViewModel> historyEntryViewModels)
	{
		SolutionUsages.Clear();
		SolutionUsages.AddRange(historyEntryViewModels);
	}
}

using System.Collections.Generic;
using System.Collections.ObjectModel;
using DynamicData;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.SolutionHistoryViews;



public class SolutionHistoryViewModel : ReactiveObject
{
	public ObservableCollection<HistoryEntryViewModel> SolutionUsages { get; } = [];


	private HistoryEntryViewModel? _selectedEntry;

	public HistoryEntryViewModel? SelectedEntry
	{
		get => _selectedEntry;
		set
		{
			this.RaiseAndSetIfChanged(ref _selectedEntry, value);
			value?.OpenSolution();
		}
	}


	public void SetHistoryEntries(IEnumerable<HistoryEntryViewModel> historyEntryViewModels)
	{
		SolutionUsages.Clear();
		SolutionUsages.AddRange(historyEntryViewModels);
	}
}

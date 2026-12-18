using System.Collections.Generic;
using System.Collections.ObjectModel;
using DynamicData;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.ProjectHistoryViews;



public class ProjectHistoryViewModel : ReactiveObject
{
	public ObservableCollection<HistoryEntryViewModel> ProjectUsages { get; } = [];


	private HistoryEntryViewModel? _selectedEntry;

	public HistoryEntryViewModel? SelectedEntry
	{
		get => _selectedEntry;
		set => this.RaiseAndSetIfChanged(ref _selectedEntry, value);
	}


	public void SetHistoryEntries(IEnumerable<HistoryEntryViewModel> historyEntryViewModels)
	{
		ProjectUsages.Clear();
		ProjectUsages.AddRange(historyEntryViewModels);
	}
}

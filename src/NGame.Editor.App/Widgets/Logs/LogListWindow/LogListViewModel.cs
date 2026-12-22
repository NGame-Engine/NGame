using System;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using DynamicData;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Logs.Data;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Logs.LogListWindow;



public class LogListViewModel : ReactiveObject, IEditorView
{
	public static LogListViewModel Example { get; } = new(
		new ReadOnlyObservableCollection<LogListEntryViewModel>([
			LogListEntryViewModel.Example,
			LogListEntryViewModel.Example,
			LogListEntryViewModel.Example
		]),
		new BehaviorSubject<string>("Selected Description")
	);


	public LogListViewModel(
		ReadOnlyObservableCollection<LogListEntryViewModel> entries,
		IObservable<string> selectedString
	)
	{
		Entries = entries;

		_selectedDescription = selectedString
			.ToProperty(this, x => x.SelectedDescription);
	}


	public ReadOnlyObservableCollection<LogListEntryViewModel> Entries { get; }

	public string DisplayName => "Logs";


	private readonly ObservableAsPropertyHelper<string> _selectedDescription;
	public string SelectedDescription => _selectedDescription.Value;
}



public class LogListViewModelFactory(
	ILogMessageStore logMessageStore
)
{
	public LogListViewModel Create()
	{
		logMessageStore
			.ObserveMessages()
			.Transform(Map)
			.ObserveOn(UiThreadScheduler.Capture())
			.Bind(out var viewModels)
			.Subscribe();

		var selectedString =
			logMessageStore
				.ObserveSelectedLogMessage()
				.Select(x => x?.Description ?? "");

		return new LogListViewModel(viewModels, selectedString);
	}


	private LogListEntryViewModel Map(LogMessage logMessage) =>
		new()
		{
			StatusIcon = logMessage.GetIcon(),
			FirstLine = logMessage.Title,
			SecondLine = FormatDescription(logMessage.Description),
			SelectThis =
				ReactiveCommand.Create(() =>
					logMessageStore.SelectEntry(logMessage)
				)
		};


	private static string FormatDescription(string description)
	{
		var lines = description.Split(Environment.NewLine);

		var firstLine = lines[0];
		var capped = firstLine[..Math.Min(firstLine.Length, 40)];

		return lines.Length < 2
			? capped
			: $"{capped} ({lines.Length - 1} more lines)";
	}
}

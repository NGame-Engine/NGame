using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Logs.LogListWindow;



public class LogListEntryViewModel : ReactiveObject
{
	public static LogListEntryViewModel Example { get; } = new()
	{
		StatusIcon = "🗨",
		FirstLine = "First line of a log list entry.",
		SecondLine = "Second line of a log list entry.",
	};


	private string _statusIcon = "";

	public string StatusIcon
	{
		get => _statusIcon;
		set => this.RaiseAndSetIfChanged(ref _statusIcon, value);
	}


	private string _firstLine = "";

	public string FirstLine
	{
		get => _firstLine;
		set => this.RaiseAndSetIfChanged(ref _firstLine, value);
	}


	private string _secondLine = "";

	public string SecondLine
	{
		get => _secondLine;
		set => this.RaiseAndSetIfChanged(ref _secondLine, value);
	}


	private ICommand? _selectThis;

	public ICommand? SelectThis
	{
		get => _selectThis;
		set => this.RaiseAndSetIfChanged(ref _selectThis, value);
	}
}

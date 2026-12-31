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


	public string StatusIcon
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";


	public string FirstLine
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";


	public string SecondLine
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";


	public ICommand? SelectThis
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}
}

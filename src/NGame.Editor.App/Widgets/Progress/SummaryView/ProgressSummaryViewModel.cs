using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress.SummaryView;



public class ProgressSummaryViewModel : ReactiveObject
{
	private bool _isVisible = true;

	public bool IsVisible
	{
		get => _isVisible;
		set => this.RaiseAndSetIfChanged(ref _isVisible, value);
	}

	private string _title = "";

	public string Title
	{
		get => _title;
		set => this.RaiseAndSetIfChanged(ref _title, value);
	}


	private double? _progress;

	public double? Progress
	{
		get => _progress;
		set => this.RaiseAndSetIfChanged(ref _progress, value);
	}

	public bool IsIndeterminate => Progress == null;

	public ICommand? OpenEditorProcessWindow { get; set; }


	public static ProgressSummaryViewModel Example { get; } =
		new()
		{
			Title = "Loading project...",
			IsVisible = true,
			Progress = 0.35
		};
}

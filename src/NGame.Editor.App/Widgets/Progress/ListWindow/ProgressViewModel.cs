using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress.ListWindow;



public class ProgressViewModel(
	string title,
	string subTitle,
	double? progress
) : ReactiveObject
{
	private double? _progress = progress;

	public string Title { get; } = title;
	public string SubTitle { get; } = subTitle;

	public bool IsIndeterminate => _progress == null;
	public double DisplayProgress => _progress * 100 ?? 0.0;


	public void SetProgress(double? progress)
	{
		_progress = progress;
		this.RaiseAndSetIfChanged(ref _progress, progress);
	}
}

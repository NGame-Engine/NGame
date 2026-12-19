using System;
using System.Reactive.Linq;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress.ListWindow;



public class ProgressViewModel : ReactiveObject
{
	public ProgressViewModel(string title, string subTitle, IObservable<double?> progress)
	{
		Title = title;
		SubTitle = subTitle;

		_progress = progress.ToProperty(this, x => x.Progress);
		_isIndeterminate = this.WhenAnyValue(x => x.Progress)
			.Select(value => value == null)
			.ToProperty(this, x => x.IsIndeterminate);
		_displayProgress = this.WhenAnyValue(x => x.Progress)
			.Select(value => value * 100 ?? 0.0)
			.ToProperty(this, x => x.DisplayProgress);
	}


	public string Title { get; }
	public string SubTitle { get; }

	private readonly ObservableAsPropertyHelper<double?> _progress;
	public double? Progress => _progress.Value;

	private readonly ObservableAsPropertyHelper<bool> _isIndeterminate;
	public bool IsIndeterminate => _isIndeterminate.Value;

	private readonly ObservableAsPropertyHelper<double> _displayProgress;
	public double DisplayProgress => _displayProgress.Value;
}

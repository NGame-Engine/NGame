using System;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress.SummaryView;



public class ProgressSummaryViewModel : ReactiveObject
{
	public ProgressSummaryViewModel(
		IObservable<bool> isVisible,
		IObservable<string> title,
		IObservable<double?> progress
	)
	{
		_isVisible = isVisible.ToProperty(this, x => x.IsVisible);
		_title = title.ToProperty(this, x => x.Title);
		_progress = progress.ToProperty(this, x => x.Progress);
		_isIndeterminate = this.WhenAnyValue(x => x.Progress)
			.Select(value => value == null)
			.ToProperty(this, x => x.IsIndeterminate);
	}


	private readonly ObservableAsPropertyHelper<bool> _isVisible;
	public bool IsVisible => _isVisible.Value;

	private readonly ObservableAsPropertyHelper<string> _title;
	public string Title => _title.Value;

	private readonly ObservableAsPropertyHelper<double?> _progress;
	public double? Progress => _progress.Value;

	private readonly ObservableAsPropertyHelper<bool> _isIndeterminate;
	public bool IsIndeterminate => _isIndeterminate.Value;

	public ICommand? OpenEditorProcessWindow { get; set; }


	public static ProgressSummaryViewModel Example { get; } =
		new(
			new BehaviorSubject<bool>(true),
			new BehaviorSubject<string>("Loading project..."),
			new BehaviorSubject<double?>(0.35)
		);
}

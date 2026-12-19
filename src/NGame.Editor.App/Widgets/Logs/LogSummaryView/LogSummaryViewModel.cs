using System;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using DynamicData;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Logs.Data;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Logs.LogSummaryView;



public class LogSummaryViewModel : ReactiveObject
{
	public static LogSummaryViewModel Example { get; } =
		new(
			new BehaviorSubject<string>("🗨"),
			new BehaviorSubject<string>("This is a log message title.")
		);


	public LogSummaryViewModel(
		IObservable<string> icon,
		IObservable<string> title
	)
	{
		_statusIcon = icon.ToProperty(this, model => model.StatusIcon);
		_title = title.ToProperty(this, model => model.Title);
	}


	private readonly ObservableAsPropertyHelper<string> _statusIcon;
	public string StatusIcon => _statusIcon.Value;


	private readonly ObservableAsPropertyHelper<string> _title;
	public string Title => _title.Value;
}



public class LogSummaryViewModelFactory(
	ILogMessageStore logMessageStore
)
{
	public LogSummaryViewModel Create()
	{
		var mostSeriousMessage =
			logMessageStore
				.ObserveMessages()
				.ToCollection()
				.Select(messages =>
					messages
						.OrderByDescending(x => x.Level)
						.FirstOrDefault()
				)
				.ObserveOn(UiThreadScheduler.Capture())
				.Publish()
				.RefCount();

		var icon = mostSeriousMessage
			.Select(x => x?.GetIcon() ?? "");

		var title = mostSeriousMessage
			.Select(x => x?.Title ?? "");

		return new LogSummaryViewModel(icon, title);
	}
}

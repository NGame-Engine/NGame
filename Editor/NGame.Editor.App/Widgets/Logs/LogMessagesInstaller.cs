using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Logs.Data;
using NGame.Editor.App.Widgets.Logs.LogListWindow;
using NGame.Editor.App.Widgets.Logs.LogSummaryView;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Widgets.UserLayouts;

namespace NGame.Editor.App.Widgets.Logs;



public static class LogMessagesInstaller
{
	public static IHostApplicationBuilder AddLogMessages(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<IEditorLogger, EditorLogger>();

		builder.Services.AddSingleton<ILogMessageStore, LogMessageStore>();

		builder.Services.AddTransient<LogSummaryViewModelFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<LogSummaryViewModelFactory>().Create());
		builder.AddView<LogSummary, LogSummaryViewModel>();

		builder.Services.AddTransient<LogListViewModelFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<LogListViewModelFactory>().Create());
		builder.AddView<LogList, LogListViewModel>();
		builder.AddView<LogListEntry, LogListEntryViewModel>();


		return builder;
	}


	public static IAvaloniaApp UseLogMessages(this IAvaloniaApp app)
	{
		app.RegisterWidget<LogListViewModel>();
		return app;
	}
}

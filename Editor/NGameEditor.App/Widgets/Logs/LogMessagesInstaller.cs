using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.Logs.Data;
using NGameEditor.App.Widgets.Logs.LogListWindow;
using NGameEditor.App.Widgets.Logs.LogSummaryView;
using NGameEditor.App.Widgets.Progress.Data;
using NGameEditor.App.Widgets.UserLayouts;

namespace NGameEditor.App.Widgets.Logs;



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

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Widgets.Progress.ListWindow;
using NGame.Editor.App.Widgets.Progress.SummaryView;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress;



public static class EditorProgressInstaller
{
	public static IHostApplicationBuilder AddEditorProgress(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<IEditorProcessService, EditorProcessService>();

		builder.Services.AddTransient<ProgressSummaryViewModelFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<ProgressSummaryViewModelFactory>().Create());
		builder.AddView<ProgressSummaryView, ProgressSummaryViewModel>();

		builder.Services.AddTransient<ProgressListViewModelFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<ProgressListViewModelFactory>().Create());
		builder.Services.AddSingleton(services =>
			new ProgressListWindow { DataContext = services.GetRequiredService<ProgressListViewModel>() }
		);
		builder.AddView<ProgressView, ProgressViewModel>();

		return builder;
	}


	public static IAvaloniaApp UseEditorProcesses(this IAvaloniaApp app)
	{
		var summaryViewModel = app.Services.GetRequiredService<ProgressSummaryViewModel>();
		var progressListWindow = app.Services.GetRequiredService<ProgressListWindow>();
		summaryViewModel.OpenEditorProcessWindow =
			ReactiveCommand.Create(progressListWindow.Show);

		var projectWindow = app.Services.GetRequiredService<IProjectEditorWindow>();
		projectWindow.Closing += progressListWindow.Close;

		return app;
	}
}

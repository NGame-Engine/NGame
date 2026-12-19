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

		builder.Services.AddSingleton<ProgressSummaryViewModel>();
		builder.AddView<ProgressSummaryView, ProgressSummaryViewModel>();
		builder.Services.AddSingleton<IProgressSummaryPresenter, ProgressSummaryPresenter>();

		builder.Services.AddSingleton(services =>
			new ProgressListWindow { DataContext = services.GetRequiredService<ProgressListViewModel>() }
		);
		builder.Services.AddSingleton<ProgressListViewModel>();
		builder.Services.AddSingleton<IProgressListPresenter, ProgressListPresenter>();
		builder.AddView<ProgressView, ProgressViewModel>();

		return builder;
	}


	public static IAvaloniaApp UseEditorProcesses(this IAvaloniaApp app)
	{
		var repository = app.Services.GetRequiredService<IEditorProcessService>();

		var summaryViewModel = app.Services.GetRequiredService<ProgressSummaryViewModel>();
		var progressListWindow = app.Services.GetRequiredService<ProgressListWindow>();
		summaryViewModel.OpenEditorProcessWindow =
			ReactiveCommand.Create(progressListWindow.Show);
		var projectWindow = app.Services.GetRequiredService<IProjectEditorWindow>();
		projectWindow.Closing += progressListWindow.Close;

		var windowPresenter = app.Services.GetRequiredService<IProgressListPresenter>();
		repository.ProcessAdded += windowPresenter.AddProcess;
		repository.ProcessRemoved += windowPresenter.RemoveProcess;

		var summaryPresenter = app.Services.GetRequiredService<IProgressSummaryPresenter>();
		repository.ProcessAdded += summaryPresenter.AddProcess;
		repository.ProcessRemoved += summaryPresenter.RemoveProcess;

		return app;
	}
}

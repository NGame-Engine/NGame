using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Windows.Launcher.Widgets.LauncherWindows;
using NGame.Editor.App.Windows.Launcher.Widgets.ProjectHistoryViews;
using NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;

namespace NGame.Editor.App.Windows.Launcher;



public static class LauncherWindowInstaller
{
	public static IHostApplicationBuilder AddLauncherWindow(this IHostApplicationBuilder builder)
	{
		builder.Services.AddTransient<ILauncherWindowOpener, LauncherWindowOpener>();

		builder.Services.AddSingleton<LauncherWindowViewModel>();
		builder.Services.AddSingleton<ILauncherWindow, LauncherWindowContainer>();

		builder.Services.AddSingleton<ProjectHistoryViewModel>();
		builder.AddView<ProjectHistoryView, ProjectHistoryViewModel>();
		builder.AddView<HistoryEntryView, HistoryEntryViewModel>();

		builder.Services.AddSingleton<ProjectOperationsViewModel>();
		builder.AddView<ProjectOperationsView, ProjectOperationsViewModel>();


		builder.Services.AddTransient<ProjectOperationsInitializer>();
		builder.Services.AddTransient<ProjectHistoryInitializer>();

		return builder;
	}


	public static IAvaloniaApp UseLauncherWindow(this IAvaloniaApp app)
	{
		app.Services.GetRequiredService<ProjectOperationsInitializer>().Initialize();
		app.Services.GetRequiredService<ProjectHistoryInitializer>().Initialize();
		app.Services.GetRequiredService<ILauncherWindowOpener>().Open();
		return app;
	}
}

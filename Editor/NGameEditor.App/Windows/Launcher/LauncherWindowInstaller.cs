using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.App.Windows.Launcher.Widgets.LauncherWindows;
using NGameEditor.App.Windows.Launcher.Widgets.ProjectHistoryViews;
using NGameEditor.App.Windows.Launcher.Widgets.ProjectOperationsViews;

namespace NGameEditor.App.Windows.Launcher;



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


		builder.Services.AddSingleton<ProjectInformationState>();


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

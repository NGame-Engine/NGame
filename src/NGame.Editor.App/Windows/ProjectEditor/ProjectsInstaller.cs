using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.App.Widgets.UserLayouts;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.App.Windows.Launcher.Services;
using NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;
using NGame.Editor.App.Windows.ProjectEditor.Services;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;
using NGame.Editor.App.Windows.ProjectSettings.ProjectSettingsWindows;

namespace NGame.Editor.App.Windows.ProjectEditor;



public static class ProjectsInstaller
{
	public static IHostApplicationBuilder AddProjects(
		this IHostApplicationBuilder builder
	)
	{
		builder
			.AddMenu()
			.AddUserLayout();

		builder.Services.AddSingleton<SceneState>();
		builder.Services.AddSingleton<SelectedEntitiesState>();

		builder.Services.AddTransient<ProjectEditorViewModel>();
		builder.Services.AddSingleton<Func<ProjectEditorViewModel>>(services =>
			services.GetRequiredService<ProjectEditorViewModel>);
		builder.Services.AddSingleton<IProjectEditorWindow, ProjectEditorWindowContainer>();
		builder.Services.AddSingleton<IProjectSettingsWindow, ProjectSettingsWindowContainer>();

		builder.Services.AddTransient<ISolutionUsageRepository, SolutionUsageRepository>();
		builder.Services.AddTransient<IProjectCreator, ProjectCreator>();
		builder.Services.AddTransient<ISceneSaver, SceneSaver>();
		builder.Services.AddTransient<IEditorExitService, EditorExitService>();

		return builder;
	}


	public static IAvaloniaApp UseProjects(this IAvaloniaApp app) =>
		app
			.UseMenu()
			.UseUserLayouts();


	public static ServiceSetup<TService> WhenProjectOpened<TService>(
		this ServiceSetup<TService> serviceSetup,
		Func<TService, Action<SolutionId>> func
	)
		where TService : notnull
	{
		var projectEditorWindow =
			serviceSetup.AvaloniaApp.Services.GetRequiredService<IProjectEditorWindow>();

		projectEditorWindow.Opened += func(serviceSetup.Service);

		return serviceSetup;
	}
}

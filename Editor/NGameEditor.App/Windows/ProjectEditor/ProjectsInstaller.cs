using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.App.Widgets.UserLayouts;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.App.Windows.Launcher.Services;
using NGameEditor.App.Windows.Launcher.Widgets.ProjectOperationsViews;
using NGameEditor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGameEditor.App.Windows.ProjectEditor;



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

		builder.Services.AddTransient<IProjectUsageRepository, ProjectUsageRepository>();
		builder.Services.AddTransient<IProjectCreator, ProjectCreator>();
		builder.Services.AddTransient<ISceneSaver, SceneSaver>();

		return builder;
	}


	public static IAvaloniaApp UseProjects(this IAvaloniaApp app) =>
		app
			.UseMenu()
			.UseUserLayouts();


	public static ServiceSetup<TService> WhenProjectOpened<TService>(
		this ServiceSetup<TService> serviceSetup,
		Func<TService, Action<ProjectId>> func
	)
		where TService : notnull
	{
		var projectEditorWindow =
			serviceSetup.AvaloniaApp.Services.GetRequiredService<IProjectEditorWindow>();

		projectEditorWindow.Opened += func(serviceSetup.Service);

		return serviceSetup;
	}
}

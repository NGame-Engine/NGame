using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Widgets.UserLayouts;
using NGameEditor.App.Windows.Launcher.Services;
using NGameEditor.App.Windows.Launcher.Widgets.ProjectOperationsViews;
using NGameEditor.App.Windows.SolutionEditor.Data;
using NGameEditor.App.Windows.SolutionEditor.Services;
using NGameEditor.App.Windows.SolutionEditor.Widgets.ConfigureSolutionDialogs;
using NGameEditor.App.Windows.SolutionEditor.Widgets.SolutionEditorWindows;

namespace NGameEditor.App.Windows.SolutionEditor;



public static class SolutionsInstaller
{
	public static IHostApplicationBuilder AddSolutions(
		this IHostApplicationBuilder builder
	)
	{
		builder
			.AddMenu()
			.AddProjectWindow()
			.AddUserLayout();


		builder.Services.AddTransient<SolutionEditorViewModel>();
		builder.Services.AddSingleton<Func<SolutionEditorViewModel>>(services =>
			services.GetRequiredService<SolutionEditorViewModel>);
		builder.Services.AddSingleton<ISolutionEditorWindow, SolutionEditorWindowContainer>();


		builder.Services.AddTransient<ISolutionConfigJsonRepository, SolutionConfigJsonRepository>();

		builder.Services.AddTransient<ISolutionConfigService, SolutionConfigService>();
		builder.Services.AddTransient<IConfigureSolutionPresenter, ConfigureSolutionPresenter>();

		builder.Services.AddTransient<IProjectUsageRepository, ProjectUsageRepository>();

		builder.Services.AddTransient<IProjectCreator, ProjectCreator>();

		builder.Services.AddTransient<ISceneSaver, SceneSaver>();


		return builder;
	}


	public static IAvaloniaApp UseSolutions(this IAvaloniaApp app) =>
		app
			.UseMenu()
			.UseUserLayouts();


	public static ServiceSetup<TService> WhenSolutionOpened<TService>(
		this ServiceSetup<TService> serviceSetup,
		Func<TService, Action<SolutionConfig>> func
	)
		where TService : notnull
	{
		var solutionConfigContainer =
			serviceSetup.AvaloniaApp.Services.GetRequiredService<ISolutionEditorWindow>();

		var service = serviceSetup.Service;
		solutionConfigContainer.Opened += func(service);

		return serviceSetup;
	}
}

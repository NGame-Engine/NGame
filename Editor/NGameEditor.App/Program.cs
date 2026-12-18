using System;
using Avalonia;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Projects;
using NGameEditor.App.Shared;
using NGameEditor.App.Widgets.FileBrowsers;
using NGameEditor.App.Widgets.Inspectors;
using NGameEditor.App.Widgets.Logs;
using NGameEditor.App.Widgets.Progress;
using NGameEditor.App.Widgets.SceneHierarchies;
using NGameEditor.App.Widgets.SceneHierarchies.Views;
using NGameEditor.App.Widgets.SceneRenderers;
using NGameEditor.App.Windows.About;
using NGameEditor.App.Windows.Launcher;
using NGameEditor.App.Windows.ObjectSelector;
using NGameEditor.App.Windows.ProjectEditor;

namespace NGameEditor.App;



static class Program
{
	[STAThread]
	public static void Main(string[] args)
	{
		var builder = AvaloniaBuilder.Create();


		builder
			.AddViewModelDependencies()
			.AddNGameEditorDomainShared()
			.AddProjects()
			.AddProjectSessions()
			.AddFileBrowser()
			.AddLauncherWindow()
			.AddLogMessages()
			.AddEditorProgress()
			.AddSceneHierarchyView()
			.AddSceneRenderer()
			.AddInspector()
			.AddObjectSelector()
			.AddSceneHierarchy();


		builder.AddAboutWindow();


		using var app = builder.BuildAvaloniaApp(args, BuildAvaloniaApp);


		app
			.UseNGameEditorDomainShared()
			.UseProjects()
			.UseProjectSessions()
			.UseFileBrowser()
			.UseLogMessages()
			.UseEditorProcesses()
			.UseSceneRenderer()
			.UseSceneHierarchyView()
			.UseInspector()
			.UseObjectSelector()
			.UseSceneHierarchy()
			.UseLauncherWindow();


		app.Run(args);
	}


	// Avalonia configuration, don't remove; also used by visual designer.
	private static AppBuilder BuildAvaloniaApp()
		=> AppBuilder.Configure<App>()
			.UsePlatformDetect()
			.WithInterFont()
			.LogToTrace();
}

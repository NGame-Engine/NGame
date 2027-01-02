using Avalonia;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers;
using NGame.Editor.App.Widgets.Inspectors;
using NGame.Editor.App.Widgets.Logs;
using NGame.Editor.App.Widgets.Progress;
using NGame.Editor.App.Widgets.SceneHierarchies;
using NGame.Editor.App.Widgets.SceneHierarchies.Views;
using NGame.Editor.App.Widgets.SceneRenderers;
using NGame.Editor.App.Windows.About;
using NGame.Editor.App.Windows.Launcher;
using NGame.Editor.App.Windows.ObjectSelector;
using NGame.Editor.App.Windows.Preferences;
using NGame.Editor.App.Windows.ProjectEditor;

namespace NGame.Editor.App;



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
			.AddSolutionSessions()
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
		builder.AddPreferencesWindow();


		using var app = builder.BuildAvaloniaApp(args, BuildAvaloniaApp);


		app
			.UseNGameEditorDomainShared()
			.UseProjects()
			.UseSolutionSessions()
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
			.With(
				new Win32PlatformOptions
				{
					RenderingMode =
					[
						Win32RenderingMode.AngleEgl,
						Win32RenderingMode.Wgl,
					],
				}
			)
			.With(
				new X11PlatformOptions
				{
					RenderingMode =
					[
						X11RenderingMode.Glx,
						X11RenderingMode.Egl,
					],
				}
			)
			.With(
				new AvaloniaNativePlatformOptions
				{
					RenderingMode =
					[
						AvaloniaNativeRenderingMode.OpenGl,
					],
				}
			)
			.WithInterFont()
			.LogToTrace();
}

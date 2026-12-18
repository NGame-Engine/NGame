using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Projects;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Windows.About.AboutWindows;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.TopBarMenus;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ProjectEditor;



public static class MenuInstaller
{
	public static IHostApplicationBuilder AddMenu(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<MenuViewModel>();
		builder.AddView<MenuView, MenuViewModel>();

		builder.Services.AddTransient<MenuInitializer>();

		return builder;
	}


	public static IAvaloniaApp UseMenu(this IAvaloniaApp app)
	{
		app.Services.GetRequiredService<MenuInitializer>().Initialize();
		return app;
	}



	private class MenuInitializer(
		MenuViewModel menuViewModel,
		IAboutWindow aboutWindow,
		ISceneSaver sceneSaver,
		IProjectSessionProvider sessionProvider,
		IProjectEditorWindow projectEditorWindow
	)
	{
		public void Initialize()
		{
			menuViewModel.SaveScene = ReactiveCommand.Create(sceneSaver.SaveCurrentScene);
			menuViewModel.OpenAboutWindow = ReactiveCommand.Create(aboutWindow.Open);
			menuViewModel.ReloadProject = ReactiveCommand.CreateFromTask(ReloadProject);
			menuViewModel.OpenDocumentation = ReactiveCommand.Create(() =>
				Process.Start(
					new ProcessStartInfo
					{
						FileName = "https://codeberg.org/NGame/NGame.Engine",
						UseShellExecute = true
					}
				)
			);
		}


		private async Task ReloadProject()
		{
			var projectId = projectEditorWindow.ProjectId;
			if (projectId == null) return;

			await sessionProvider.Load(projectId);
		}
	}
}

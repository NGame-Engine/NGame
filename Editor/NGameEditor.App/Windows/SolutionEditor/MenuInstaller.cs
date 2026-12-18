using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Windows.About.AboutWindows;
using NGameEditor.App.Windows.SolutionEditor.Widgets.TopBarMenus;
using ReactiveUI;

namespace NGameEditor.App.Windows.SolutionEditor;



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
		ISceneSaver sceneSaver
	)
	{
		public void Initialize()
		{
			menuViewModel.SaveScene = ReactiveCommand.Create(sceneSaver.SaveCurrentScene);
			menuViewModel.OpenAboutWindow = ReactiveCommand.Create(aboutWindow.Open);
			menuViewModel.OpenDocumentation = ReactiveCommand.Create(() =>
				Process.Start(
					new ProcessStartInfo
					{
						FileName = "https://github.com/NGame-Engine/NGame/wiki",
						UseShellExecute = true
					}
				)
			);
		}
	}
}

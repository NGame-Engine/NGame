using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace NGame.Platform.Editor.Setup;



public static class EditorPlatformInstaller
{
	public static IHostApplicationBuilder AddEditorPlatform(
		this IHostApplicationBuilder builder
	)
	{
		builder.AddNGame();


		builder.Services.AddSingleton<IWindow>(
			_ =>
			{
				var options = WindowOptions.Default;
				options.Size = new Vector2D<int>(800, 600);
				options.Title = "LearnOpenGL with Silk.NET";
				options.IsEventDriven = true;
				var window = Window.Create(options);


				window.IsVisible = false;
				window.Initialize();

				return window;
			}
		);

		builder.Services.AddSingleton<IView>(
			services => services.GetRequiredService<IWindow>());

		return builder;
	}


	public static IHost UseEditorPlatform(this IHost app) =>
		app
			.UseNGame();
}

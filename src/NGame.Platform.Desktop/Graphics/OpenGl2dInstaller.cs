using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Common;
using NGame.Platform.Desktop.Graphics.Gui;
using NGame.Platform.Desktop.Graphics.Scenes;
using NGame.Platform.Desktop.Graphics.Sprites;
using NGame.Platform.Desktop.Graphics.Texts;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



public static class OpenGl2DInstaller
{
	public static IHostApplicationBuilder AddOpenGl2D(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.Configure<WindowSettings>(
			builder.Configuration.GetSection(WindowSettings.JsonKey)
		);

		builder.Services.AddFactory<IView, ViewFactory>();

		builder.Services.AddSingleton(services =>
			services.GetRequiredService<IView>().CreateOpenGL());

		builder.Services.AddSingleton(services =>
			GlobalDataBuffer.Create(services.GetRequiredService<IGraphicsApi>()));
		
		builder.Services.AddSingleton<IGraphicsApi, GraphicsApi>();

		builder.Services.AddSingleton<ScreenClearer>();

		builder.Services.AddSingleton<TextureRegistry>();
		builder.Services.AddFactory<QuadShader, QuadShaderFactory>();

		builder
			.AddCamera()
			.AddSprites()
			.AddGui()
			.AddText();


		builder.Services.AddTransient<ViewEventConnector>();

		return builder;
	}



	extension(IHost app)
	{
		internal IHost BeforeViewDestroyed<TService>(Action<TService> action)
			where TService : notnull
		{
			var view = app.Services.GetRequiredService<IView>();
			var service = app.Services.GetRequiredService<TService>();
			view.Closing += () => action(service);

			return app;
		}


		public IHost WhenResizingFramebuffer<TService>(
			Func<TService, Action<Vector2D<int>>> action
		)
			where TService : notnull
		{
			var lifeCycle = app.Services.GetRequiredService<IView>();
			var service = app.Services.GetRequiredService<TService>();
			lifeCycle.FramebufferResize += action(service);

			return app;
		}


		public IHost UseOpenGl2D()
		{
			var viewEventConnector =
				app.Services.GetRequiredService<ViewEventConnector>();
			viewEventConnector.ConnectViewEvents();

			app.WhenResizingFramebuffer((INGameMyraRenderer x) => x.Resize);

			app
				.UseUpdateable<ScreenClearer>()
				.UseCamera()
				.UseSprites()
				.UseGui()
				.UseText()
				.BeforeViewDestroyed((TextureRegistry x) => x.UnloadAll());

			return app;
		}
	}
}

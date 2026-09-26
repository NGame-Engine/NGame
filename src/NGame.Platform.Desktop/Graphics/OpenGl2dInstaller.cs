using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Platform.Desktop.Graphics.Scenes;
using NGame.Platform.Desktop.Graphics.Sprites;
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

		builder.Services.AddTransient<ViewFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<ViewFactory>().Create());

		builder.Services.AddSingleton(services =>
			services.GetRequiredService<IView>().CreateOpenGL());

		builder.Services.AddSingleton(services =>
			GlobalDataBuffer.Create(services.GetRequiredService<GL>()));

		builder.Services.AddSingleton<OpenGlRenderer>();

		builder.Services.AddSingleton<TextureRegistry>();

		builder
			.AddCamera()
			.AddSprites();


		builder.Services.AddTransient<ViewEventConnector>();

		return builder;
	}



	extension(IHost app)
	{
		internal IHost UsePipeline<TPipeline>()
			where TPipeline : IPipeline
		{
			var openGlRenderer = app.Services.GetRequiredService<OpenGlRenderer>();
			var pipeline = app.Services.GetRequiredService<TPipeline>();
			openGlRenderer.AddPipeline(pipeline);

			return app;
		}


		public IHost UseOpenGl2D()
		{
			var viewEventConnector =
				app.Services.GetRequiredService<ViewEventConnector>();
			viewEventConnector.ConnectViewEvents();

			app
				.UseCamera()
				.UseSprites();

			return app;
		}
	}
}

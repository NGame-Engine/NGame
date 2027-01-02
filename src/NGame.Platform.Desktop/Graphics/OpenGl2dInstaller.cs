using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Rendering;
using NGame.Rendering.SilkNet;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



public static class OpenGl2dInstaller
{
	public static IHostApplicationBuilder AddOpenGl2D(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.Configure<WindowSettings>(
			builder.Configuration.GetSection(WindowSettings.JsonKey)
		);

		builder.Services.AddFactory<IView, ViewFactory>();
		builder.Services.AddFactory<SilkNetRenderer, SilkNetRendererFactory>();

		builder.Services.AddSingleton(
			services => new RetainingTextureFactory(
				services.GetRequiredService<SilkNetRenderer>()
			)
		);
		builder.Services.AddSingleton<ITextureFactory>(
			services => services.GetRequiredService<RetainingTextureFactory>()
		);
		builder.Services.AddSingleton<ITextureImageDecoder, StbTextureImageDecoder>();

		builder.AddSceneRendering();

		builder.Services.AddSingleton<DesktopRenderHost>();
		builder.Services.AddTransient<ViewEventConnector>();

		return builder;
	}



	extension(IHost app)
	{
		public IHost WhenResizingFramebuffer<TService>(
			Func<TService, Action<Vector2D<int>>> action
		)
			where TService : notnull
		{
			var view = app.Services.GetRequiredService<IView>();
			var service = app.Services.GetRequiredService<TService>();
			view.FramebufferResize += action(service);

			return app;
		}


		public IHost UseOpenGl2D()
		{
			app.UseSceneRendering();
			var viewEventConnector =
				app.Services.GetRequiredService<ViewEventConnector>();
			viewEventConnector.ConnectViewEvents();

			return app.UseAOTNGameTypesInThisAssembly();
		}
	}
}

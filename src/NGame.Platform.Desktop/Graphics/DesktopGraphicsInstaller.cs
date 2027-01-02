using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Rendering;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



public static class DesktopGraphicsInstaller
{
	public static IHostApplicationBuilder AddDesktopGraphics(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.Configure<WindowSettings>(
			builder.Configuration.GetSection(WindowSettings.JsonKey)
		);
		builder.Services.Configure<DesktopGraphicsSettings>(
			builder.Configuration.GetSection(DesktopGraphicsSettings.JsonKey)
		);

		builder.Services.AddSingleton<DesktopGraphicsSession>();
		builder.Services.AddSingleton(
			services => services.GetRequiredService<DesktopGraphicsSession>().View
		);
		builder.Services.AddSingleton(
			services => new RetainingTextureFactory(
				services.GetRequiredService<DesktopGraphicsSession>().TextureFactory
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
		public IHost UseDesktopGraphics()
		{
			app.UseSceneRendering();
			var viewEventConnector =
				app.Services.GetRequiredService<ViewEventConnector>();
			viewEventConnector.ConnectViewEvents();

			return app.UseAOTNGameTypesInThisAssembly();
		}
	}
}

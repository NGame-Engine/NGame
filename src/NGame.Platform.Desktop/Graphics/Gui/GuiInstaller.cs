using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Myra;
using Myra.Platform;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Gui;



public static class GuiInstaller
{
	public static IHostApplicationBuilder AddGui(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<GuiRendererSystem>();
		builder.Services.AddSingleton<IMyraPlatform, MyraPlatform>();
		builder.Services.AddFactory<INGameMyraRenderer, MyraRendererFactory>();

		return builder;
	}


	public static IHost UseGui(this IHost app)
	{
		var myraPlatform = app.Services.GetRequiredService<IMyraPlatform>();
		MyraEnvironment.Platform = myraPlatform;

		return app
			.UseComponentSerializer(GraphicsComponentContext.Default.GuiRenderer)
			.UseSystem<GuiRendererSystem, GuiRenderer>()
			.BeforeViewDestroyed<GuiRendererSystem>(x => x.Destroy())
			.BeforeViewDestroyed<INGameMyraRenderer>(x => x.Destroy());
	}
}

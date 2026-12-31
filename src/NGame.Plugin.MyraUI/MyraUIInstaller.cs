using FontStashSharp.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Myra;
using Myra.Platform;
using NGame.Assets;
using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.MyraUI;



public static class MyraUIInstaller
{
	public static IHostApplicationBuilder AddMyraUI(
			this IHostApplicationBuilder builder
	)
	{
		builder.AddJsonContext(MyraUIContext.Default);

		builder.Services.AddSingleton<MyraRenderer>();
		builder.Services.AddSingleton<IMyraRenderer>(services =>
				services.GetRequiredService<MyraRenderer>());
		builder.Services.AddSingleton<MyraTexture2DManager>();
		builder.Services.AddSingleton<ITexture2DManager>(services =>
				services.GetRequiredService<MyraTexture2DManager>());
		builder.Services.AddSingleton<IMyraPlatform, MyraPlatform>();
		builder.Services.AddSingleton<GuiRendererSystem>();
		builder.Services.AddSingleton<IRenderPass>(services =>
				services.GetRequiredService<GuiRendererSystem>());

		return builder;
	}


	public static IHost UseMyraUI(this IHost app)
	{
		MyraEnvironment.Platform =
				app.Services.GetRequiredService<IMyraPlatform>();

		return app
				.UseAOTNGameTypesInThisAssembly()
				.UseComponentListener<GuiRendererSystem, GuiRenderer>();
	}
}

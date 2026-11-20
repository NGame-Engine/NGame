using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Gui;

namespace NGame.Platform.Desktop.Graphics.Apis;



public static class GraphicsApiInstaller
{
	public static IHostApplicationBuilder AddGraphicsApi(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<LowLevelCalls>();
		
		builder.Services.AddSingleton<TextureRegistry>();
		builder.Services.AddSingleton<TextureAssetLoader>();

		builder.Services.AddSingleton<BufferApi>();
		builder.Services.AddSingleton<ShaderApi>();
		builder.Services.AddFactory<SpriteApi, SpriteApiFactory>();
		builder.Services.AddSingleton<TextApi>();
		builder.Services.AddFactory<QuadApi, QuadApiFactory>();

		return builder;
	}


	public static IHost UseGraphicsApi(this IHost app) =>
		app
			.WhenResizingFramebuffer((INgMyraRenderer x) => x.Resize)
			.BeforeViewDestroyed((QuadApi x) => x.Destroy())
			.BeforeViewDestroyed((TextApi x) => x.Destroy())
			.BeforeViewDestroyed((SpriteApi x) => x.Destroy())
			.BeforeViewDestroyed((TextureRegistry x) => x.UnloadAllTextures());
}

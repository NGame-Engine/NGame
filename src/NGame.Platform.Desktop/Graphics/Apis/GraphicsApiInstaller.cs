using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Apis;



public static class GraphicsApiInstaller
{
	public static IHostApplicationBuilder AddGraphicsApi(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<TextureRegistry>();
		builder.Services.AddSingleton<TextureAssetLoader>();

		builder.Services.AddSingleton<BufferApi>();
		builder.Services.AddSingleton<TextureApi>();
		builder.Services.AddSingleton<ShaderApi>();
		builder.Services.AddSingleton<IGraphicsApi, GraphicsApi>();
		builder.Services.AddFactory<SpriteApi, SpriteApiFactory>();
		builder.Services.AddSingleton<TextApi>();
		builder.Services.AddFactory<QuadApi, QuadApiFactory>();

		return builder;
	}


	public static IHost UseGraphicsApi(this IHost app) =>
		app
			.WhenResizingFramebuffer((QuadApi x) => x.Resize)
			.BeforeViewDestroyed((IGraphicsApi x) => x.Destroy());
}

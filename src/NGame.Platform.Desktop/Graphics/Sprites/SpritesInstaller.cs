using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Sprites;



public static class SpritesInstaller
{
	public static IHostApplicationBuilder AddSprites(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddFactory<SpriteSystem, SpriteSystemFactory>();
		builder.Services.AddSingleton<SpriteSorter>();
		builder.Services.AddFactory<AtlasBuffer, AtlasBufferFactory>();

		return builder;
	}


	public static IHost UseSprites(this IHost app) =>
		app
			.UseSystem<SpriteSystem, SpriteRenderer>()
			.BeforeViewDestroyed((SpriteSystem x) => x.Destroy());
}

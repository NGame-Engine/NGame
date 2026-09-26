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
		builder.Services.AddTransient<SpriteSystemFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<SpriteSystemFactory>().Create());

		return builder;
	}


	public static IHost UseSprites(this IHost app) =>
		app
			.UseUpdateable<SpriteSystem>()
			.UseComponentListener<SpriteSystem, SpriteRenderer>()
			.UsePipeline<SpriteSystem>();
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.DefaultComponents;
using DefaultAssetContext = NGame.DefaultComponents.DefaultAssetContext;
using DefaultComponentContext = NGame.DefaultComponents.DefaultComponentContext;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class DefaultComponentsInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddDefaultComponents()
		{
			builder.Services.AddSingleton<TransformChildSystem>();

			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseDefaultComponents()
		{
			app.UseComponentSerializer(DefaultComponentContext.Default.Transform);
			app.UseComponentSerializer(DefaultComponentContext.Default.TransformChild);
			app.UseComponentSerializer(DefaultComponentContext.Default.Camera);
			app.UseComponentSerializer(DefaultComponentContext.Default.GuiRenderer);
			app.UseComponentSerializer(DefaultComponentContext.Default.SpriteRenderer);
			app.UseComponentSerializer(DefaultComponentContext.Default.TileMapRenderer);

			app
				.UseAssetType<AudioClip>(DefaultAssetContext.Default.AudioClip)
				.UseAssetType<Texture>(DefaultAssetContext.Default.Texture);

			app.UseSystem<TransformChildSystem, TransformChild>();

			return app;
		}
	}
}

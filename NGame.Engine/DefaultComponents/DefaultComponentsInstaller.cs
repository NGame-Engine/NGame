using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Engine;


namespace NGame.DefaultComponents;



public static class DefaultComponentsInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddDefaultComponents()
		{
			builder.Services.AddSingleton<TransformSystem>();

			builder
				.AddJsonContext(DefaultAssetContext.Default)
				.AddJsonContext(DefaultComponentContext.Default);

			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseDefaultComponents()
		{
			var jsonOptions =
				app.Services.GetRequiredService<INGameJsonSerializerOptions>();

			app.UseComponentSerializer(jsonOptions.GetComponentTypeInfo<Transform>());
			app.UseComponentSerializer(jsonOptions.GetComponentTypeInfo<Camera>());
			app.UseComponentSerializer(jsonOptions
				.GetComponentTypeInfo<SpriteRenderer>());
			app.UseComponentSerializer(
				jsonOptions.GetComponentTypeInfo<TileMapRenderer>());

			app
				.UseAssetType(jsonOptions.GetAssetTypeInfo<AudioClip>())
				.UseAssetType(jsonOptions.GetAssetTypeInfo<Texture>())
				.UseAssetType(jsonOptions.GetAssetTypeInfo<TextureAtlas>());

			app.UseSystem<TransformSystem, Transform>();

			return app;
		}
	}
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets.SerializerProxies;
using NGame.Engine;
using NGame.Prefabs.Serializers;
using NGame.Prefabs.StartupScenes;

namespace NGame.Prefabs;



public static class PrefabsInstaller
{
	public static IHostApplicationBuilder AddPrefabs(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddOptions();

		builder.Services.Configure<SceneAssetsConfiguration>(
			builder.Configuration.GetSection(SceneAssetsConfiguration.JsonElementName));

		builder.Services.AddSingleton<IPrefabCache, PrefabCache>();
		builder.Services.AddTransient<IPrefabJsonProvider, PrefabJsonProvider>();
		builder.Services.AddTransient<IPrefabSerializer, PrefabSerializer>();
		builder.Services.AddTransient<IPrefabInstantiator, PrefabInstantiator>();
		builder.Services.AddTransient<IJsonMerger, JsonMerger>();

		builder.Services.AddSingleton
			<IComponentSerializerCollection, ComponentSerializerCollection>();
		builder.Services.AddTransient<IPrefabLoader, PrefabLoader>();


		return builder;
	}



	extension(IHost app)
	{
		public IHost UsePrefabs()
		{
			var assetJsonConverterImplementation =
				app.Services.GetRequiredService<IAssetJsonConverterImplementation>();

			assetJsonConverterImplementation.AddTypeToIgnore(typeof(Prefab));

			return app;
		}
	}
}

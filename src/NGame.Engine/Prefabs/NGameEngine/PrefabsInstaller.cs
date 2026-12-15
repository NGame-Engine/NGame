using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets.SerializerProxies;
using NGame.Prefabs;
using NGame.Prefabs.Serializers;
using NGame.Prefabs.StartupScenes;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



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


		public IHost LoadStartSceneFromConfiguration()
		{
			var sceneLoader = app.Services.GetRequiredService<IPrefabLoader>();
			sceneLoader.LoadStartSceneFromConfiguration();

			return app;
		}


		public IHost UseComponentSerializers(params ComponentTypeDescriptor[] descriptors)
		{
			var componentSerializerCollection =
				app.Services.GetRequiredService<IComponentSerializerCollection>();

			foreach (var descriptor in descriptors)
			{
				componentSerializerCollection.Add(descriptor.Serializer, descriptor.Type);
			}

			return app;
		}
	}
}

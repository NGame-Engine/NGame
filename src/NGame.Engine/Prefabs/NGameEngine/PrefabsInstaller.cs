using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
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
	// TODO Get rid of RequiresUnreferencedCode
	[RequiresUnreferencedCode("RequiresUnreferencedCode")]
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


		public IHost UseComponentSerializer<TComponent>(
			Func<object, string> serialize,
			Func<JsonNode, object?> deserialize
		)
		{
			var componentSerializerCollection =
				app.Services.GetRequiredService<IComponentSerializerCollection>();

			var serializer = new FunctionComponentSerializer(
				typeof(TComponent), serialize, deserialize);

			componentSerializerCollection.UseSerializer(serializer);

			return app;
		}


		public IHost UseComponentSerializer<TComponent>(
			JsonTypeInfo<TComponent> typeInfo
		) =>
			app.UseComponentSerializer<TComponent>(
				obj => JsonSerializer.Serialize(obj, typeInfo),
				node => node.Deserialize(typeInfo)
			);


		[RequiresUnreferencedCode(
			"Default JSON serializer is not supported in trimming mode.")]
		[RequiresDynamicCode(
			"Default JSON serializer is not supported in trimming mode.")]
		public IHost UseComponentSerializer<TComponent>() =>
			app.UseComponentSerializer<TComponent>(
				obj => JsonSerializer.Serialize(obj),
				node => node.Deserialize<TComponent>()
			);


		public IHost LoadStartSceneFromConfiguration()
		{
			var sceneLoader = app.Services.GetRequiredService<IPrefabLoader>();
			sceneLoader.LoadStartSceneFromConfiguration();

			return app;
		}
	}
}

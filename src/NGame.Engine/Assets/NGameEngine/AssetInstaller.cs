using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.JsonConverters;
using NGame.Assets.SerializerProxies;
using NGame.Assets.Storages;
using NGame.Assets.ZipStorages;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class AssetInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddAssets()
		{
			builder
				.AddDefaultJsonConverters()
				.AddZipStorage();

			builder.Services.AddTransient<IAssetJsonConverterImplementation,
				AssetJsonConverterImplementation>();

			builder.Services.AddSingleton<IAssetStorageRegistry, AssetStorageRegistry>();
			builder.Services.AddSingleton<IAssetProvider, AssetProvider>();

			builder.Services
				.AddSingleton<IAssetSerializerRegistry, AssetSerializerRegistry>();

			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseAssets()
		{
			AssetJsonConverter.Implementation =
				app.Services.GetRequiredService<IAssetJsonConverterImplementation>();
			return app;
		}


		public IHost UseAssetType<TAsset>(
			Func<Asset, string> serialize,
			Func<string, TAsset?> deserialize
		) where TAsset : Asset
		{
			var assetTypeRegistry =
				app.Services.GetRequiredService<IAssetSerializerRegistry>();

			var serializer = new FunctionAssetSerializer<TAsset>(serialize, deserialize);
			assetTypeRegistry.Add<TAsset>(serializer);
			return app;
		}


		public IHost UseAssetType<T>(JsonTypeInfo<T> jsonTypeInfo)
			where T : Asset =>
			app.UseAssetType<T>(
				asset => JsonSerializer.Serialize(asset, jsonTypeInfo),
				json => JsonNode.Parse(json).Deserialize(jsonTypeInfo)
			);
	}
}

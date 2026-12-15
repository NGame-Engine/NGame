using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.FileStorages;
using NGame.Assets.JsonConverters;
using NGame.Assets.SerializerProxies;
using NGame.Assets.Storages;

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
				.AddFileStorage();

			builder.Services
				.AddSingleton<INGameJsonSerializerOptions, NGameJsonSerializerOptions>();

			builder.Services.AddTransient<IAssetJsonConverterImplementation,
				AssetJsonConverterImplementation>();

			builder.Services
				.AddFactory<IAssetRegistry, AssetRegistryFactory>();
			builder.Services.AddSingleton<IAssetProvider, AssetProvider>();

			builder.Services
				.AddSingleton<IAssetSerializerRegistry, AssetSerializerRegistry>();

			return builder;
		}


		/// <summary>
		/// Adds a source-generated context to the shared resolver chain.
		/// The engine's default converters then apply to its types, so a context
		/// does not need to repeat them in <c>JsonSourceGenerationOptions</c>.
		/// </summary>
		public IHostApplicationBuilder AddJsonContext(
			JsonSerializerContext jsonSerializerContext
		)
		{
			builder.Services.AddSingleton<IJsonTypeInfoResolver>(jsonSerializerContext);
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
		

		public IHost UseAssetSerializers(params AssetTypeDescriptor[] descriptors)
		{
			var assetTypeRegistry =
				app.Services.GetRequiredService<IAssetSerializerRegistry>();

			foreach (var descriptor in descriptors)
			{
				assetTypeRegistry.Add(descriptor.Serializer, descriptor.Type);
			}

			return app;
		}
	}
}

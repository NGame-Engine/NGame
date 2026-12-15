using System.Diagnostics.CodeAnalysis;
using System.Reflection;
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


		[RequiresUnreferencedCode(
			"JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode(
			"JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public IHost UseAssetsInAssemblyWithType<T>()
		{
			return app.UseAssetsInAssembly(typeof(T).Assembly);
		}


		[RequiresUnreferencedCode(
			"JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode(
			"JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public IHost UseAssetsInAssembly(Assembly assembly)
		{
			var assetTypes =
				assembly
					.GetTypes()
					.Where(x => AssetAttribute.GetFrom(x) != null);

			foreach (var assetType in assetTypes)
			{
				app.UseAssetType(assetType);
			}

			return app;
		}


		[RequiresUnreferencedCode(
			"JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode(
			"JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public IHost UseAssetType<TAsset>() where TAsset : Asset =>
			app.UseAssetType(typeof(TAsset));


		[RequiresUnreferencedCode(
			"JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode(
			"JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public IHost UseAssetType(Type assetType) =>
			app.UseAssetSerializer(
				AssetSerializer.FromType(assetType), assetType);


		public IHost UseAssetType<TAsset>(JsonTypeInfo<TAsset> jsonTypeInfo)
			where TAsset : Asset =>
			app.UseAssetSerializer(
				AssetSerializer.FromJsonTypeInfo(jsonTypeInfo), typeof(TAsset));


		private IHost UseAssetSerializer(IAssetSerializer assetSerializer, Type assetType)
		{
			var assetTypeRegistry =
				app.Services.GetRequiredService<IAssetSerializerRegistry>();
			assetTypeRegistry.Add(assetSerializer, assetType);
			return app;
		}
	}
}

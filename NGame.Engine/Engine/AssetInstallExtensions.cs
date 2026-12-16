using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.Storages;

namespace NGame.Engine;



public static class AssetInstallExtensions
{
	extension(IHost app)
	{
		[RequiresUnreferencedCode("Not trimming compatible.")]
		[RequiresDynamicCode("Not trimming compatible.")]
		public IHost UseAssetsInAssemblyWithType<T>()
		{
			return app.UseAssetsInAssembly(typeof(T).Assembly);
		}


		[RequiresUnreferencedCode("Not trimming compatible.")]
		[RequiresDynamicCode("Not trimming compatible.")]
		public IHost UseAssetsInAssembly(Assembly assembly)
		{
			var assetTypes =
				assembly
					.GetTypes()
					.Where(x => AssetAttribute.GetFrom(x) != null)
					.ToArray();

			app.UseAssetTypes(assetTypes);

			return app;
		}


		// Ignoring warning with pragma because it's a currently unfixed compiler bug
		// See https://github.com/dotnet/roslyn/issues/80024
#pragma warning disable CS8620


		[RequiresUnreferencedCode("Not trimming compatible.")]
		[RequiresDynamicCode("Not trimming compatible.")]
		public IHost UseAssetTypes(params Type[] assetType) =>
			app.UseAssetSerializers(
				assetType
					.Select(x =>
						new AssetTypeDescriptor(AssetSerializer.FromType(x), x)
					)
					.ToArray()
			);


		[RequiresUnreferencedCode("Not trimming compatible.")]
		[RequiresDynamicCode("Not trimming compatible.")]
		public IHost UseAssetType<TAsset>() where TAsset : Asset =>
			app.UseAssetTypes(typeof(TAsset));


		public IHost UseAssetType<TAsset>(JsonTypeInfo<TAsset> jsonTypeInfo)
			where TAsset : Asset =>
			app.UseAssetSerializers(
				new AssetTypeDescriptor(
					AssetSerializer.FromJsonTypeInfo(jsonTypeInfo),
					typeof(TAsset)
				)
			);
#pragma warning restore CS8620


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

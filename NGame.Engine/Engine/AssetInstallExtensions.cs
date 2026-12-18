using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Aot;
using NGame.Assets;
using NGame.Assets.Storages;

namespace NGame.Engine;



public static class AssetInstallExtensions
{
	extension(IHost app)
	{
		/// <summary>
		/// Registers every asset, component and script type of the entry assembly.
		/// </summary>
		[RequiresUnreferencedCode(Messages.Trimming)]
		[RequiresDynamicCode(Messages.Trimming)]
		public IHost UseNGameTypesInThisAssembly() =>
			app.UseNGameTypesInThisAssembly(
				Assembly.GetEntryAssembly()
				?? throw new InvalidOperationException(
					"There is no entry assembly. Pass the assembly explicitly."
				)
			);


		/// <summary>
		/// Registers a single asset type by resolving its serializer at runtime.
		/// </summary>
		[RequiresUnreferencedCode(Messages.Trimming)]
		[RequiresDynamicCode(Messages.Trimming)]
		public IHost UseAsset<TAsset>() where TAsset : Asset =>
			app.UseAssetSerializers(
				[
					new(
						AssetSerializer.FromType(typeof(TAsset)),
						typeof(TAsset),
						AssetAttribute.GetDiscriminator(typeof(TAsset)),
						AssetAttribute.GetName(typeof(TAsset))
					)
				]
			);


		/// <summary>
		/// Registers asset types, so that their discriminator can be resolved to a
		/// serializer and their CLR type can be resolved to a discriminator.
		/// <para>
		/// The generated registration of an assembly calls this with the descriptors
		/// of the assets that assembly declares. Call it directly only for an asset
		/// type that must be registered outside of that.
		/// </para>
		/// </summary>
		public IHost UseAssetSerializers(params AssetTypeDescriptor[] descriptors)
		{
			var assetTypeRegistry =
				app.Services.GetRequiredService<IAssetSerializerRegistry>();

			foreach (var descriptor in descriptors)
			{
				assetTypeRegistry.Add(descriptor);
			}

			return app;
		}
	}
}

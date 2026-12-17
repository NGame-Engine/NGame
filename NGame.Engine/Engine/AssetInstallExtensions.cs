using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.Storages;

namespace NGame.Engine;



public static class AssetInstallExtensions
{
	extension(IHost app)
	{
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

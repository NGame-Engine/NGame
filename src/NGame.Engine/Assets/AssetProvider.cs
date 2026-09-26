using NGame.Assets.Storages;
using NGame.Engine;

namespace NGame.Assets;



public interface IAssetProvider
{
	Asset? GetAsset(string discriminator, Guid id);
	TAsset? GetAsset<TAsset>(Guid id) where TAsset : Asset;
	string GetAssetJson(Guid assetId);
	byte[] GetData(Guid assetId);
}



internal sealed class AssetProvider(
	IAssetStorageRegistry assetStorageRegistry,
	IAssetSerializerRegistry assetSerializerRegistry
) : IAssetProvider
{
	public Asset? GetAsset(string discriminator, Guid id)
	{
		var assetStorage = assetStorageRegistry.GetAssetStorage(id);
		var json = assetStorage.GetAssetJson(id);

		var serializer = assetSerializerRegistry.GetByDiscriminator(discriminator);
		return serializer.Deserialize(json);
	}


	public TAsset? GetAsset<TAsset>(Guid id) where TAsset : Asset
	{
		var discriminator =
			AssetAttribute.GetDiscriminator(typeof(TAsset));

		return (TAsset?)GetAsset(discriminator, id);
	}


	public string GetAssetJson(Guid assetId)
	{
		var assetStorage = assetStorageRegistry.GetAssetStorage(assetId);
		return assetStorage.GetAssetJson(assetId);
	}


	public byte[] GetData(Guid assetId)
	{
		var assetStorage = assetStorageRegistry.GetAssetStorage(assetId);
		return assetStorage.GetData(assetId);
	}
}

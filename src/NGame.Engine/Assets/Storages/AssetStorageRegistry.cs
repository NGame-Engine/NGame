namespace NGame.Assets.Storages;



public interface IAssetStorageRegistry
{
	IAssetStorage GetAssetStorage(Guid id);
}



internal class AssetStorageRegistry(
	IEnumerable<IAssetStorage> assetStorages
) : IAssetStorageRegistry
{
	public IAssetStorage GetAssetStorage(Guid id)
	{
		if (!assetStorages.Any())
		{
			throw new InvalidOperationException("No asset storages registered");
		}
		
		var assetStorage = assetStorages.FirstOrDefault(x => x.HasAsset(id));
		
		return assetStorage ?? throw new InvalidOperationException(
			       $"Unable to find asset reader for ID {id}");
	}
}

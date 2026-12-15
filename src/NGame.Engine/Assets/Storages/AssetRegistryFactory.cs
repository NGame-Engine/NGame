using NGame.Engine;

namespace NGame.Assets.Storages;



internal class AssetRegistryFactory (IEnumerable<IAssetStorage> assetStorages)
	: IFactory<IAssetRegistry>
{
	public IAssetRegistry Create()
	{
		var storages = new Dictionary<Guid, IAssetStorage>();
		
		foreach (var assetStorage in assetStorages)
		{
			foreach (var assetId in assetStorage.AssetIds)
			{
				if (storages.TryGetValue(assetId, out var existingStorage))
				{
					throw new InvalidOperationException(
						$"Asset id '{assetId}' is provided by both " +
						$"'{existingStorage.GetType().Name}' and " +
						$"'{assetStorage.GetType().Name}'."
					);
				}

				storages.Add(assetId, assetStorage);
			}
		}

		return new AssetRegistry(storages);
	}
}

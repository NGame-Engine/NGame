using NGame.Assets.Storages;
using NGame.Engine;

namespace NGame.Assets;



public interface IAssetProvider
{
	Asset? GetAsset(string discriminator, Guid id);
	byte[] GetData(Guid assetId);


	Task<Asset?> GetAssetAsync(
		string discriminator,
		Guid id,
		CancellationToken ct = default
	);


	Task<string> GetAssetJsonAsync(Guid assetId, CancellationToken ct = default);
	Task<byte[]> GetDataAsync(Guid assetId, CancellationToken ct = default);
}



internal sealed class AssetProvider(
	IAssetStorageRegistry assetStorageRegistry,
	IAssetSerializerRegistry assetSerializerRegistry
) : IAssetProvider
{
	private readonly Dictionary<Guid, Asset> _cache = [];
	private readonly Lock _cacheLock = new();


	public Asset? GetAsset(string discriminator, Guid id)
	{
		lock (_cacheLock)
		{
			if (_cache.TryGetValue(id, out var cachedAsset))
			{
				return cachedAsset;
			}

			var assetStorage = assetStorageRegistry.GetAssetStorage(id);
			var json = assetStorage.GetAssetJson(id);

			var serializer = assetSerializerRegistry.GetByDiscriminator(discriminator);
			var asset = serializer.Deserialize(json);

			if (asset is null) return null;

			_cache[id] = asset;

			return asset;
		}
	}


	public async Task<Asset?> GetAssetAsync(
		string discriminator,
		Guid id,
		CancellationToken ct = default
	)
	{
		lock (_cacheLock)
		{
			if (_cache.TryGetValue(id, out var cachedAsset))
			{
				return cachedAsset;
			}
		}

		var assetStorage = assetStorageRegistry.GetAssetStorage(id);
		var json = await assetStorage.GetAssetJsonAsync(id, ct);

		var serializer = assetSerializerRegistry.GetByDiscriminator(discriminator);
		var asset = serializer.Deserialize(json);
		if (asset is null) return null;

		lock (_cacheLock)
		{
			_cache[id] = asset;
		}

		return asset;
	}


	public async Task<string> GetAssetJsonAsync(
		Guid assetId,
		CancellationToken ct = default
	)
	{
		var assetStorage = assetStorageRegistry.GetAssetStorage(assetId);
		return await assetStorage.GetAssetJsonAsync(assetId, ct);
	}


	public byte[] GetData(Guid assetId)
	{
		var assetStorage = assetStorageRegistry.GetAssetStorage(assetId);
		return assetStorage.GetData(assetId);
	}


	public async Task<byte[]> GetDataAsync(Guid assetId, CancellationToken ct = default)
	{
		var assetStorage = assetStorageRegistry.GetAssetStorage(assetId);
		return await assetStorage.GetDataAsync(assetId, ct);
	}
}

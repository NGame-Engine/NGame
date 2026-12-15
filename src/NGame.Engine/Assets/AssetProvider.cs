using NGame.Assets.Storages;
using NGame.Engine;

namespace NGame.Assets;



public interface IAssetProvider
{
	Asset? GetAsset(string discriminator, Guid id);


	Task<Asset?> GetAssetAsync(
		string discriminator,
		Guid id,
		CancellationToken ct = default
	);


	Task<byte[]> GetAssetJsonAsync(Guid assetId, CancellationToken ct = default);
	byte[] GetData(Guid assetId);
	Task<byte[]> GetDataAsync(Guid assetId, CancellationToken ct = default);
	Task PreloadReferencesAsync(byte[] json, CancellationToken ct = default);
}



internal sealed class AssetProvider(
	IAssetRegistry assetRegistry,
	IAssetSerializerRegistry assetSerializerRegistry
) : IAssetProvider
{
	public Asset? GetAsset(string discriminator, Guid id)
	{
		if (assetRegistry.TryGetValue(id, out var cachedAsset))
		{
			return cachedAsset;
		}

		var assetStorage = assetRegistry.GetAssetStorage(id);
		var json = assetStorage.GetAssetJson([id])[id];

		var serializer = assetSerializerRegistry.GetByDiscriminator(discriminator);
		var asset = serializer.Deserialize(json);

		assetRegistry.Set(id, asset);

		return asset;
	}


	public Task<Asset?> GetAssetAsync(
		string discriminator,
		Guid id,
		CancellationToken ct = default
	) =>
		assetRegistry.GetOrAdd(id, _ => LoadAssetAsync(discriminator, id, ct));


	public async Task PreloadReferencesAsync(byte[] json, CancellationToken ct = default)
	{
		var references = AssetReferenceScanner.Scan(json);
		if (references.Count == 0) return;

		var pending = assetRegistry.ReserveLoads(references);

		if (pending.Count == 0) return;

		try
		{
			var jsons = await ReadJsonAsync(pending, ct);
			await DeserializeAllAsync(pending, jsons, ct);
		}
		catch (Exception exception)
		{
			foreach (var asset in pending)
			{
				asset.Completion.TrySetException(exception);
			}

			throw;
		}
		finally
		{
			foreach (var asset in pending)
			{
				assetRegistry.TryRemovePending(asset.Reference.Id);
			}
		}
	}


	private async Task<Dictionary<Guid, byte[]>> ReadJsonAsync(
		IReadOnlyList<PendingAsset> pending,
		CancellationToken ct
	)
	{
		var jsons = new Dictionary<Guid, byte[]>(pending.Count);

		var groups = pending
			.GroupBy(x => assetRegistry.GetAssetStorage(x.Reference.Id));

		foreach (var group in groups)
		{
			var assetIds = group.Select(x => x.Reference.Id).ToList();
			var groupJsons = await group.Key.GetAssetJsonAsync(assetIds, ct);

			foreach (var (assetId, json) in groupJsons)
			{
				jsons[assetId] = json;
			}
		}

		return jsons;
	}


	private async Task DeserializeAllAsync(
		IReadOnlyList<PendingAsset> pending,
		Dictionary<Guid, byte[]> jsons,
		CancellationToken ct
	)
	{
		foreach (var asset in pending)
		{
			var json = jsons[asset.Reference.Id];
			var loadedAsset = await DeserializeWithPreloadAsync(
				asset.Reference.Discriminator,
				asset.Reference.Id,
				json,
				ct
			);

			asset.Completion.SetResult(loadedAsset);
		}
	}


	private async Task<Asset?> DeserializeWithPreloadAsync(
		string discriminator,
		Guid id,
		byte[] json,
		CancellationToken ct
	)
	{
		await PreloadReferencesAsync(json, ct);

		var serializer = assetSerializerRegistry.GetByDiscriminator(discriminator);
		var asset = serializer.Deserialize(json);
		assetRegistry.Set(id, asset);
		return asset;
	}


	private async Task<Asset?> LoadAssetAsync(
		string discriminator,
		Guid id,
		CancellationToken ct
	)
	{
		try
		{
			var assetStorage = assetRegistry.GetAssetStorage(id);
			var json = (await assetStorage.GetAssetJsonAsync([id], ct))[id];

			return await DeserializeWithPreloadAsync(discriminator, id, json, ct);
		}
		finally
		{
			assetRegistry.TryRemovePending(id);
		}
	}


	public async Task<byte[]> GetAssetJsonAsync(
		Guid assetId,
		CancellationToken ct = default
	)
	{
		var assetStorage = assetRegistry.GetAssetStorage(assetId);
		var jsons = await assetStorage.GetAssetJsonAsync([assetId], ct);
		return jsons[assetId];
	}


	public byte[] GetData(Guid assetId)
	{
		var assetStorage = assetRegistry.GetAssetStorage(assetId);
		return assetStorage.GetData(assetId);
	}


	public async Task<byte[]> GetDataAsync(Guid assetId, CancellationToken ct = default)
	{
		var assetStorage = assetRegistry.GetAssetStorage(assetId);
		return await assetStorage.GetDataAsync(assetId, ct);
	}
}



public sealed record PendingAsset(
	AssetReference Reference,
	TaskCompletionSource<Asset?> Completion
);

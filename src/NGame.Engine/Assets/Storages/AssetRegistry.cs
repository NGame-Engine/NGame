using System.Collections.Concurrent;
using NGame.Engine;

namespace NGame.Assets.Storages;



public interface IAssetRegistry
{
	IAssetStorage GetAssetStorage(Guid id);
	bool TryGetValue(Guid id, out Asset? cachedAsset);
	void Set(Guid id, Asset? asset);
	Task<Asset?> GetOrAdd(Guid id, Func<Guid, Task<Asset?>> valueFactory);
	bool TryRemovePending(Guid id);
	List<PendingAsset> ReserveLoads(IReadOnlyList<AssetReference> references);
}



internal class AssetRegistry(Dictionary<Guid, IAssetStorage> storages) : IAssetRegistry
{
	private readonly Dictionary<Guid, Asset?> _cache = [];
	private readonly Lock _cacheLock = new();
	private readonly ConcurrentDictionary<Guid, Task<Asset?>> _inFlight = new();


	public IAssetStorage GetAssetStorage(Guid id)
	{
		if (storages.TryGetValue(id, out var assetStorage))
		{
			return assetStorage;
		}

		throw new InvalidOperationException($"Unable to find asset reader for ID {id}");
	}


	public bool TryGetValue(Guid id, out Asset? cachedAsset)
	{
		lock (_cacheLock)
		{
			return _cache.TryGetValue(id, out cachedAsset);
		}
	}


	public void Set(Guid id, Asset? asset)
	{
		lock (_cacheLock)
		{
			_cache[id] = asset;
		}
	}


	public Task<Asset?> GetOrAdd(Guid id, Func<Guid, Task<Asset?>> valueFactory)
	{
		lock (_cacheLock)
		{
			if (_cache.TryGetValue(id, out var cachedAsset))
			{
				return Task.FromResult(cachedAsset);
			}
		}

		return _inFlight.GetOrAdd(id, valueFactory);
	}


	public bool TryRemovePending(Guid id) => _inFlight.TryRemove(id, out _);
	
	public List<PendingAsset> ReserveLoads(IReadOnlyList<AssetReference> references)
	{
		var pending = new List<PendingAsset>(references.Count);

		lock (_cacheLock)
		{
			foreach (var reference in references)
			{
				if (_cache.ContainsKey(reference.Id)) continue;

				var completion = new TaskCompletionSource<Asset?>(
					TaskCreationOptions.RunContinuationsAsynchronously
				);

				if (!_inFlight.TryAdd(reference.Id, completion.Task)) continue;

				pending.Add(new PendingAsset(reference, completion));
			}
		}

		return pending;
	}
}

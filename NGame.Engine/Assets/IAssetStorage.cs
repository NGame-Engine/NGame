namespace NGame.Assets;



public interface IAssetStorage
{
	IReadOnlyCollection<Guid> AssetIds { get; }
	bool HasAsset(Guid assetId);
	Dictionary<Guid, byte[]> GetAssetJson(IEnumerable<Guid> assetIds);
	Task<Dictionary<Guid, byte[]>> GetAssetJsonAsync(
		IEnumerable<Guid> assetIds,
		CancellationToken ct = default
	);
	byte[] GetData(Guid assetId);
	Task<byte[]> GetDataAsync(Guid assetId, CancellationToken ct = default);
}

namespace NGame.Assets;



public interface IAssetStorage
{
	bool HasAsset(Guid assetId);
	string GetAssetJson(Guid assetId);
	Task<string> GetAssetJsonAsync(Guid assetId, CancellationToken ct = default);
	byte[] GetData(Guid assetId);
	Task<byte[]> GetDataAsync(Guid assetId, CancellationToken ct = default);
}

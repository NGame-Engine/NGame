namespace NGame.Assets;



public interface IAssetStorage
{
	bool HasAsset(Guid assetId);
	string GetAssetJson(Guid assetId);
	byte[] GetData(Guid assetId);
}

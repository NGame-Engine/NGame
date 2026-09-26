using NGame.Engine;

namespace NGame.Assets;



public class FunctionAssetSerializer<TAsset>(
	Func<Asset, string> serialize,
	Func<string, TAsset?> deserialize
) : IAssetSerializer
	where TAsset : Asset
{
	public string Serialize(Asset asset) => serialize(asset);
	public Asset? Deserialize(string json) => deserialize(json);
}

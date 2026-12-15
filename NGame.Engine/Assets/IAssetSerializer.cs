using NGame.Engine;

namespace NGame.Assets;



public interface IAssetSerializer
{
	string Serialize(Asset asset);
	Asset? Deserialize(byte[] json);
}

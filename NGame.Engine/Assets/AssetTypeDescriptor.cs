namespace NGame.Assets;



public class AssetTypeDescriptor(IAssetSerializer serializer, Type type)
{
	public IAssetSerializer Serializer { get; } = serializer;
	public Type Type { get; } = type;
}

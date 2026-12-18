namespace NGame.Assets;



public class AssetTypeDescriptor(
	IAssetSerializer serializer,
	Type type,
	string discriminator,
	string name
)
{
	public IAssetSerializer Serializer { get; } = serializer;
	public Type Type { get; } = type;
	public string Discriminator { get; } = discriminator;
	public string Name { get; } = name;
}

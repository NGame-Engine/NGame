using NGame.Engine;

namespace NGame.Assets.Storages;



public interface IAssetSerializerRegistry
{
	void Add<T>(IAssetSerializer assetSerializer);
	IAssetSerializer GetByDiscriminator(string discriminator);
	IAssetSerializer GetForType(Type assetType);
}



internal class AssetSerializerRegistry : IAssetSerializerRegistry
{
	private readonly Dictionary<string, IAssetSerializer> _serializers = [];


	public void Add<T>(IAssetSerializer assetSerializer)
	{
		var discriminator = AssetAttribute.GetDiscriminator(typeof(T));
		_serializers.Add(discriminator, assetSerializer);
	}


	public IAssetSerializer GetByDiscriminator(string discriminator) =>
		_serializers[discriminator];


	public IAssetSerializer GetForType(Type assetType)
	{
		var discriminator = AssetAttribute.GetDiscriminator(assetType);
		return _serializers[discriminator];
	}
}

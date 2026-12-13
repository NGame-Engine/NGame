using NGame.Engine;

namespace NGame.Assets.Storages;



public interface IAssetSerializerRegistry
{
	void Add(IAssetSerializer assetSerializer, Type type);
	IAssetSerializer GetByDiscriminator(string discriminator);
	IAssetSerializer GetForType(Type assetType);
}



internal class AssetSerializerRegistry : IAssetSerializerRegistry
{
	private readonly Dictionary<string, IAssetSerializer> _serializers = [];


	public void Add(IAssetSerializer assetSerializer, Type type)
	{
		var discriminator = AssetAttribute.GetDiscriminator(type);
		_serializers.Add(discriminator, assetSerializer);
	}


	public IAssetSerializer GetByDiscriminator(string discriminator)
	{
		if (_serializers.TryGetValue(discriminator, out var serializer))
		{
			return serializer;
		}

		var registered = string.Join(", ", _serializers.Keys.OrderBy(x => x));

		throw new InvalidOperationException(
			$"No asset serializer is registered for discriminator '{discriminator}'. " +
			$"Registered discriminators: {registered}."
		);
	}


	public IAssetSerializer GetForType(Type assetType)
	{
		var discriminator = AssetAttribute.GetDiscriminator(assetType);

		try
		{
			return GetByDiscriminator(discriminator);
		}
		catch (InvalidOperationException)
		{
			throw new InvalidOperationException(
				$"No asset serializer is registered for type '{assetType.FullName}' " +
				$"(discriminator '{discriminator}')."
			);
		}
	}
}

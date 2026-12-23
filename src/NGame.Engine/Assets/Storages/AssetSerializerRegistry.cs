namespace NGame.Assets.Storages;



public interface IAssetSerializerRegistry
{
	void Add(AssetTypeDescriptor assetType);
	IAssetSerializer GetByDiscriminator(string discriminator);
	IAssetSerializer GetForType(Type assetType);
	string GetDiscriminator(Type assetType);
}



internal class AssetSerializerRegistry : IAssetSerializerRegistry
{
	private readonly Dictionary<string, AssetTypeDescriptor> _byDiscriminator = [];
	private readonly Dictionary<Type, AssetTypeDescriptor> _byType = [];


	public void Add(AssetTypeDescriptor assetType)
	{
		if (_byDiscriminator.TryGetValue(assetType.Discriminator, out var existing))
		{
			throw new InvalidOperationException(
				$"Discriminator '{assetType.Discriminator}' is already registered for type " +
				$"'{existing.Type.FullName}'. Cannot register type '{assetType.Type.FullName}'."
			);
		}

		if (_byType.TryGetValue(assetType.Type, out var existingType))
		{
			throw new InvalidOperationException(
				$"Type '{assetType.Type.FullName}' is already registered with discriminator " +
				$"'{existingType.Discriminator}'. Cannot register discriminator " +
				$"'{assetType.Discriminator}'."
			);
		}

		_byDiscriminator.Add(assetType.Discriminator, assetType);
		_byType.Add(assetType.Type, assetType);
	}


	public IAssetSerializer GetByDiscriminator(string discriminator)
	{
		if (_byDiscriminator.TryGetValue(discriminator, out var assetType))
		{
			return assetType.Serializer;
		}

		var keys = _byDiscriminator.Keys.OrderBy(x => x, StringComparer.Ordinal);
		var registered = string.Join(", ", keys);

		throw new InvalidOperationException(
			$"No asset serializer is registered for discriminator '{discriminator}'. " +
			$"Registered discriminators: {registered}."
		);
	}


	public IAssetSerializer GetForType(Type assetType) =>
		GetDescriptor(assetType).Serializer;


	public string GetDiscriminator(Type assetType) =>
		GetDescriptor(assetType).Discriminator;


	private AssetTypeDescriptor GetDescriptor(Type assetType)
	{
		if (_byType.TryGetValue(assetType, out var descriptor))
		{
			return descriptor;
		}

		throw new InvalidOperationException(
			$"No asset serializer is registered for type '{assetType.FullName}'."
		);
	}
}

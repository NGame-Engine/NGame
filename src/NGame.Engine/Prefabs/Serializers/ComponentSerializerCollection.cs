namespace NGame.Prefabs.Serializers;



internal interface IComponentSerializerCollection
{
	void Add(ComponentTypeDescriptor componentType);
	IComponentSerializer GetSerializer(string discriminator);
}



internal class ComponentSerializerCollection : IComponentSerializerCollection
{
	private readonly Dictionary<string, ComponentTypeDescriptor> _serializers = [];


	public void Add(ComponentTypeDescriptor componentType)
	{
		if (_serializers.TryGetValue(componentType.Discriminator, out var existing))
		{
			throw new InvalidOperationException(
				$"Discriminator '{componentType.Discriminator}' is already registered for type " +
				$"'{existing.Type.FullName}'. Cannot register type " +
				$"'{componentType.Type.FullName}'."
			);
		}

		_serializers.Add(componentType.Discriminator, componentType);
	}


	public IComponentSerializer GetSerializer(string discriminator)
	{
		if (_serializers.TryGetValue(discriminator, out var componentType))
		{
			return componentType.Serializer;
		}

		var keys = _serializers.Keys.OrderBy(x => x, StringComparer.Ordinal);
		var registered = string.Join(", ", keys);

		throw new InvalidOperationException(
			$"No component serializer is registered for discriminator '{discriminator}'. " +
			$"Registered discriminators: {registered}."
		);
	}
}

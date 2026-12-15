using NGame.Engine;

namespace NGame.Prefabs.Serializers;



internal interface IComponentSerializerCollection
{
	void Add(IComponentSerializer serializer, Type descriptorType);
	IComponentSerializer GetSerializer(string discriminator);
}



internal class ComponentSerializerCollection : IComponentSerializerCollection
{
	private readonly Dictionary<string, IComponentSerializer> _serializers = [];


	public void Add(IComponentSerializer serializer, Type type)
	{
		var discriminator = ComponentAttribute.GetDiscriminator(type);
		_serializers.Add(discriminator, serializer);
	}


	public IComponentSerializer GetSerializer(string discriminator)
	{
		if (_serializers.TryGetValue(discriminator, out var serializer))
		{
			return serializer;
		}

		var registered = string.Join(", ", _serializers.Keys.OrderBy(x => x));

		throw new InvalidOperationException(
			$"No component serializer is registered for discriminator '{discriminator}'. " +
			$"Registered discriminators: {registered}."
		);
	}
}

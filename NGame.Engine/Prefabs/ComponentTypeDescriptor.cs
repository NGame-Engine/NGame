using NGame.Prefabs.Serializers;

namespace NGame.Prefabs;



public class ComponentTypeDescriptor(
	IComponentSerializer serializer,
	Type type,
	string discriminator,
	string name
)
{
	public IComponentSerializer Serializer { get; } = serializer;
	public Type Type { get; } = type;
	public string Discriminator { get; } = discriminator;
	public string Name { get; } = name;
}

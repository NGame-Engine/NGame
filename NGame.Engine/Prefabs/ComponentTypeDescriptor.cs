using NGame.Prefabs.Serializers;

namespace NGame.Prefabs;



public class ComponentTypeDescriptor(IComponentSerializer serializer, Type type)
{
	public IComponentSerializer Serializer { get; } = serializer;
	public Type Type { get; } = type;
}

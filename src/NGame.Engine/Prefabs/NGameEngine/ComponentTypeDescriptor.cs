using NGame.Prefabs;
using NGame.Prefabs.Serializers;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public class ComponentTypeDescriptor(IComponentSerializer serializer, Type type)
{
	public IComponentSerializer Serializer { get; } = serializer;
	public Type Type { get; } = type;
}

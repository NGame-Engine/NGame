using NGame.Prefabs.Serializers;

namespace NGame.Prefabs;



public class ComponentTypeDescriptor(
	IComponentSerializer serializer,
	Type type,
	string discriminator,
	string name,
	Func<int, Array> createArray
)
{
	public IComponentSerializer Serializer { get; } = serializer;
	public Type Type { get; } = type;
	public string Discriminator { get; } = discriminator;
	public string Name { get; } = name;

	/// <summary>
	/// Creates the array that stores the components of <see cref="Type"/> in
	/// a chunk.
	/// </summary>
	public Func<int, Array> CreateArray { get; } = createArray;
}

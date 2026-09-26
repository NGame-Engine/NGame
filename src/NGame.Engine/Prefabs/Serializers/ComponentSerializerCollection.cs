using System.Text.Json.Nodes;

namespace NGame.Prefabs.Serializers;



internal interface IComponentSerializerCollection
{
	void UseSerializer(IComponentSerializer serializer);
	IComponentSerializer? GetSerializer(JsonNode jsonNode);
}



internal class ComponentSerializerCollection : IComponentSerializerCollection
{
	private readonly List<IComponentSerializer> _componentSerializers = [];


	public void UseSerializer(IComponentSerializer serializer) =>
		_componentSerializers.Add(serializer);


	public IComponentSerializer? GetSerializer(JsonNode jsonNode) =>
		_componentSerializers
			.FirstOrDefault(x => x.CanSerialize(jsonNode));
}

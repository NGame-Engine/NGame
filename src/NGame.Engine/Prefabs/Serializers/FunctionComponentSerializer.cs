using System.Text.Json.Nodes;
using NGame.Engine;

namespace NGame.Prefabs.Serializers;



internal class FunctionComponentSerializer(
	Type type,
	Func<object, string> serialize,
	Func<JsonNode, object?> deserialize
) : IComponentSerializer
{
	private readonly string _discriminator =
		ComponentAttribute.GetDiscriminator(type);


	public bool CanSerialize(JsonNode jsonNode)
	{
		var typeDiscriminatorNode = jsonNode["$type"];
		if (typeDiscriminatorNode == null) return false;

		var typeDiscriminator = typeDiscriminatorNode.GetValue<string>();
		return typeDiscriminator == _discriminator;
	}


	public string Serialize(object obj) => serialize(obj);


	public object? Deserialize(JsonNode jsonNode) =>
		deserialize(jsonNode);
}

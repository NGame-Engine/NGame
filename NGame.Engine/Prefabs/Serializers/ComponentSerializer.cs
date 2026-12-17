using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace NGame.Prefabs.Serializers;



public interface IComponentSerializer
{
	string Serialize(object obj);
	object? Deserialize(JsonNode jsonNode);
}



public class ComponentSerializer(
	Type type,
	Func<object, string> serialize,
	Func<JsonNode, object?> deserialize
) : IComponentSerializer
{
	public static ComponentSerializer FromJsonTypeInfo<TComponent>(
		JsonTypeInfo<TComponent> jsonTypeInfo
	) =>
		new(
			typeof(TComponent),
			obj => JsonSerializer.Serialize(obj, jsonTypeInfo),
			node => node.Deserialize(jsonTypeInfo)
		);


	public string Serialize(object obj)
	{
		if (obj.GetType() == type) return serialize(obj);

		throw new ArgumentException(
			$"Expected component of type {type.FullName}, got {obj.GetType().FullName}.",
			nameof(obj));
	}


	public object? Deserialize(JsonNode jsonNode)
	{
		try
		{
			return deserialize(jsonNode);
		}
		catch (Exception e)
		{
			var message = $"Exception while trying to parse JSON {jsonNode}";
			throw new InvalidOperationException(message, e);
		}
	}
}

using System.Text.Json;
using System.Text.Json.Nodes;
using NGame.Engine;

namespace NGame.Prefabs.Serializers;



public interface IPrefabSerializer
{
	Prefab Deserialize(JsonNode jsonNode);
}



internal class PrefabSerializer(
	IComponentSerializerCollection componentSerializerCollection
) : IPrefabSerializer
{
	public Prefab Deserialize(JsonNode jsonNode)
	{
		var idString = jsonNode[nameof(Prefab.Id)]?.GetValue<string>()
		               ?? throw new JsonException();
		var id = Guid.Parse(idString);

		var name = jsonNode[nameof(Prefab.Name)]?.GetValue<string>() ?? "";

		var prefab = new Prefab { Id = id, Name = name };

		var components =
			jsonNode["Components"]
				?.AsArray()
				.Where(x => x != null)
				.Select(x => x!)
			?? [];

		foreach (var jsonComponent in components)
		{
			var discriminatorNode =
				jsonComponent["$type"] ?? throw new InvalidOperationException(
					$"Entity {id} has no '$type' on component: {jsonComponent}");

			var discriminator = discriminatorNode.GetValue<string>();

			var componentSerializer =
				componentSerializerCollection.GetSerializer(discriminator);

			var component =
				componentSerializer.Deserialize(jsonComponent) ??
				throw new InvalidOperationException("Deserialized to null");

			prefab.Components.Add(component);
		}

		var children =
			jsonNode["Children"]
				?.AsArray()
				.Where(x => x != null)
				.Select(x => x!)
			?? [];

		foreach (var child in children)
		{
			var childPrefab =
				Deserialize(child)
				?? throw new InvalidOperationException(
					$"Child deserialized to null for entity {prefab.Id}");

			prefab.Children.Add(childPrefab);
		}

		return prefab;
	}
}

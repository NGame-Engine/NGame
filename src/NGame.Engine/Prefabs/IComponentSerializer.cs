using System.Text.Json.Nodes;

namespace NGame.Prefabs;



public interface IComponentSerializer
{
	bool CanSerialize(JsonNode jsonNode);
	string Serialize(object obj);
	object? Deserialize(JsonNode jsonNode);
}

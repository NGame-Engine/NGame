using System.Text.Json.Nodes;

namespace NGame.Prefabs.Serializers;



public interface IPrefabCache
{
	bool HasPrefab(Guid id);
	JsonNode GetPrefab(Guid id);
	void AddPrefab(Guid id, JsonNode jsonNode);
}



internal class PrefabCache : IPrefabCache
{
	private readonly Dictionary<Guid, JsonNode> _cachedPrefabs = [];
	private readonly Lock _lock = new();


	public bool HasPrefab(Guid id)
	{
		lock (_lock) return _cachedPrefabs.ContainsKey(id);
	}


	public JsonNode GetPrefab(Guid id)
	{
		lock (_lock) return _cachedPrefabs[id];
	}


	public void AddPrefab(Guid id, JsonNode jsonNode)
	{
		lock (_lock) _cachedPrefabs[id] = jsonNode;
	}
}

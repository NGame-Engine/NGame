using System.Text.Json.Nodes;

namespace NGame.Prefabs.Serializers;



internal interface IPrefabCache
{
	bool HasPrefab(Guid id);
	JsonNode GetPrefab(Guid id);
	void AddPrefab(Guid id, JsonNode jsonNode);
}



internal class PrefabCache : IPrefabCache
{
	private readonly Dictionary<Guid, JsonNode> _cachedPrefabs = [];

	public bool HasPrefab(Guid id) => _cachedPrefabs.ContainsKey(id);
	public JsonNode GetPrefab(Guid id) => _cachedPrefabs[id];


	public void AddPrefab(Guid id, JsonNode jsonNode) =>
		_cachedPrefabs.Add(id, jsonNode);
}

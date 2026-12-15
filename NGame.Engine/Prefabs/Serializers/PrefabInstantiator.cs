using System.Text.Json.Nodes;
using NGame.Engine;

namespace NGame.Prefabs.Serializers;



internal interface IPrefabInstantiator
{
	Task<Prefab> LoadAsync(Guid id, CancellationToken ct = default);
	Entity Instantiate(Prefab prefab);
}



internal class PrefabInstantiator(
	IPrefabCache prefabCache,
	IPrefabJsonProvider prefabJsonProvider,
	IPrefabSerializer prefabSerializer,
	IEcs ecs
) : IPrefabInstantiator
{
	public async Task<Prefab> LoadAsync(Guid id, CancellationToken ct = default)
	{
		var jsonNode = await GetOrLoadMergedNodeAsync(id, ct);
		return prefabSerializer.Deserialize(jsonNode);
	}


	public Entity Instantiate(Prefab prefab) =>
		InstantiateRecursively(prefab);


	private async Task<JsonNode> GetOrLoadMergedNodeAsync(Guid id, CancellationToken ct)
	{
		if (prefabCache.HasPrefab(id)) return prefabCache.GetPrefab(id);

		var prefab = await prefabJsonProvider.GetMergedNode(id, ct);
		prefabCache.AddPrefab(id, prefab);
		return prefab;
	}


	private Entity InstantiateRecursively(Prefab filledPrefab)
	{
		var entity =
			ecs
				.AddEntity(filledPrefab.Name, filledPrefab.Id)
				.WithComponents(filledPrefab.Components);

		foreach (var child in filledPrefab.Children)
		{
			InstantiateRecursively(child);
		}

		return entity.Entity;
	}
}

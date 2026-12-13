using System.Text.Json.Nodes;
using NGame.Engine;

namespace NGame.Prefabs.Serializers;



internal interface IPrefabInstantiator
{
	Task<Entity> Instantiate(Guid id, CancellationToken ct = default);
}



internal class PrefabInstantiator(
	IPrefabCache prefabCache,
	IPrefabJsonProvider prefabJsonProvider,
	IPrefabSerializer prefabSerializer,
	IEcs ecs
) : IPrefabInstantiator
{
	public async Task<Entity> Instantiate(Guid id, CancellationToken ct = default)
	{
		var jsonNode =
			prefabCache.HasPrefab(id)
				? prefabCache.GetPrefab(id)
				: await LoadMergedJsonNode(id, ct);

		var deserializedPrefab = prefabSerializer.Deserialize(jsonNode);
		return InstantiateRecursively(deserializedPrefab);
	}


	private async Task<JsonNode> LoadMergedJsonNode(Guid id, CancellationToken ct)
	{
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

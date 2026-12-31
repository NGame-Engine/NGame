using System.Text.Json.Nodes;
using NGame.Engine;

namespace NGame.Prefabs.Serializers;



internal interface IPrefabInstantiator
{
	Task<Prefab> LoadAsync(Guid id, CancellationToken ct = default);
	Guid Instantiate(Prefab prefab);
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


	public Guid Instantiate(Prefab prefab) =>
		InstantiateRecursively(prefab);


	private async Task<JsonNode> GetOrLoadMergedNodeAsync(Guid id, CancellationToken ct)
	{
		if (prefabCache.HasPrefab(id)) return prefabCache.GetPrefab(id);

		var prefab = await prefabJsonProvider.GetMergedNode(id, ct);
		prefabCache.AddPrefab(id, prefab);
		return prefab;
	}


	private Guid InstantiateRecursively(Prefab filledPrefab)
	{
		var entityId =
			ecs
				.AddEntity(filledPrefab.Name)
				.WithComponents(filledPrefab.Components)
				.EntityId;

		foreach (var child in filledPrefab.Children)
		{
			var childEntityId = InstantiateRecursively(child);
			AssignParent(child, childEntityId, entityId);
		}

		return entityId;
	}


	private void AssignParent(
		Prefab childPrefab,
		Guid childEntityId,
		Guid parentEntityId
	)
	{
		var component = childPrefab.Components.FirstOrDefault(x => x is Transform);
		if (component is not Transform transform) return;

		transform.ParentId = parentEntityId;
		ecs.UpdateExistingComponent(childEntityId, transform);
	}
}

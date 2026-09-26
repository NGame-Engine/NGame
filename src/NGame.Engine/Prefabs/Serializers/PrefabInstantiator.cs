using System.Text.Json.Nodes;
using NGame.Engine;

namespace NGame.Prefabs.Serializers;



internal interface IPrefabInstantiator
{
	Entity Instantiate(Guid id);
}



internal class PrefabInstantiator(
	IPrefabCache prefabCache,
	IPrefabJsonProvider prefabJsonProvider,
	IPrefabSerializer prefabSerializer,
	IEcs ecs
) : IPrefabInstantiator
{
	public Entity Instantiate(Guid id)
	{
		var jsonNode =
			prefabCache.HasPrefab(id)
				? prefabCache.GetPrefab(id)
				: LoadMergedJsonNode(id);

		var deserializedPrefab = prefabSerializer.Deserialize(jsonNode);
		return InstantiateRecursively(deserializedPrefab);
	}


	private JsonNode LoadMergedJsonNode(Guid id)
	{
		var prefab = prefabJsonProvider.GetMergedNode(id);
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

using System.Text.Json;
using System.Text.Json.Nodes;
using NGame.Assets;
using NGame.Engine;

namespace NGame.Prefabs.Serializers;



public interface IPrefabJsonProvider
{
	Task<JsonNode> GetMergedNode(Guid id, CancellationToken ct = default);
}



internal class PrefabJsonProvider(
	IAssetProvider assetProvider,
	IJsonMerger jsonMerger
) : IPrefabJsonProvider
{
	public async Task<JsonNode> GetMergedNode(Guid id, CancellationToken ct = default)
	{
		var prefabJson = await assetProvider.GetAssetJsonAsync(id, ct);
		await assetProvider.PreloadReferencesAsync(prefabJson, ct);

		var jsonNode =
			JsonNode.Parse(prefabJson)
			?? throw new InvalidOperationException($"Prefab {id} JsonNode is null");

		await MergePrefabsRecursively(id, jsonNode, ct);
		return jsonNode;
	}


	private async Task MergePrefabsRecursively(Guid rootPrefabId, JsonNode jsonNode, CancellationToken ct)
	{
		var jsonObject =
			jsonNode.GetValueKind() == JsonValueKind.Object
				? jsonNode.AsObject()
				: throw new InvalidOperationException(
					$"Non-object (child) prefab in prefab {rootPrefabId}"
				);

		var id =
			jsonObject[nameof(Entity.Id)]?.GetValue<Guid>() ??
			throw new InvalidOperationException("No entity ID in prefab entity");


		const string prefabName = nameof(Entity.PrefabId);

		if (jsonObject.TryGetPropertyValue(prefabName, out var prefabIdNode) &&
			prefabIdNode != null)
		{
			var prefabId = prefabIdNode.GetValue<Guid>();
			var prefabJson = await assetProvider.GetAssetJsonAsync(prefabId, ct);
			await assetProvider.PreloadReferencesAsync(prefabJson, ct);

			var prefabNode =
				JsonNode.Parse(prefabJson)
				?? throw new InvalidOperationException($"Prefab {id} is null");

			var prefabJsonObject = prefabNode.AsObject();
			jsonMerger.Merge(prefabJsonObject, jsonObject);
		}


		const string childrenName = nameof(Prefab.Children);

		if (!jsonObject.TryGetPropertyValue(childrenName, out var children) ||
			children == null)
		{
			return;
		}

		var jsonArray = children.AsArray();
		foreach (var childNode in jsonArray)
		{
			var childPrefabNode =
				childNode ??
				throw new InvalidOperationException($"Child of prefab {id} is null");

			await MergePrefabsRecursively(rootPrefabId, childPrefabNode, ct);
		}
	}
}

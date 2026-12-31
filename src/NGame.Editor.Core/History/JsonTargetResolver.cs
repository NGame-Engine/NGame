using System.Text.Json.Nodes;
using ErrorOr;
using NGame.Assets;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Prefabs;

namespace NGame.Editor.Core.History;



internal sealed record EntityLocation(
	JsonObject Node,
	JsonArray ParentArray,
	int Index,
	Guid? ParentEntityId
);



internal static class JsonTargetResolver
{
	public static ErrorOr<JsonObject> ResolveNode(
		AssetDocument document,
		ValueTarget target
	)
	{
		if (target.EntityId == null) return document.Root;

		if (!TryFindEntity(document.Root, target.EntityId.Value, out var location))
		{
			return Error.Failure(
				"Undo.TargetMissing",
				$"Entity '{target.EntityId}' no longer exists"
			);
		}

		if (target.ComponentIndex == null) return location.Node;

		if (location.Node[PrefabConventions.Components] is not JsonArray components ||
			target.ComponentIndex.Value < 0 ||
			target.ComponentIndex.Value >= components.Count ||
			components[target.ComponentIndex.Value] is not JsonObject component)
		{
			return Error.Failure(
				"Undo.TargetMissing",
				$"Component {target.ComponentIndex} of entity '{target.EntityId}' no longer exists"
			);
		}

		if (target.ComponentDiscriminator != null &&
			component[AssetConventions.ComponentTypePropertyName]?.GetValue<string>() !=
			target.ComponentDiscriminator)
		{
			return Error.Failure(
				"Undo.TargetMissing",
				$"Component {target.ComponentIndex} of entity '{target.EntityId}' changed type"
			);
		}

		return component;
	}


	public static ErrorOr<EntityLocation> FindEntity(
		AssetDocument document,
		Guid entityId
	) =>
		TryFindEntity(document.Root, entityId, out var location)
			? location
			: Error.Failure(
				"Undo.TargetMissing",
				$"Entity '{entityId}' no longer exists"
			);


	public static bool TryFindEntity(
		JsonObject root,
		Guid entityId,
		out EntityLocation location
	)
	{
		if (root[PrefabConventions.Children] is JsonArray rootChildren &&
			TryFindEntity(rootChildren, null, entityId, out location))
		{
			return true;
		}

		location = null!;
		return false;
	}


	public static JsonValueSlot ReadSlot(JsonObject node, JsonPathStep[] path)
	{
		if (path.Length == 0) return JsonValueSlot.Of(node);

		if (!TryNavigateToParent(node, path, out var parent)) return JsonValueSlot.Absent;

		return ReadFinal(parent!, path[^1]);
	}


	public static ErrorOr<Success> WriteSlot(
		AssetDocument document,
		ValueTarget target,
		JsonValueSlot slot
	) =>
		ResolveNode(document, target).Then(node => WriteSlot(node, target.Path, slot));


	private static ErrorOr<Success> WriteSlot(
		JsonObject node,
		JsonPathStep[] path,
		JsonValueSlot slot
	)
	{
		if (path.Length == 0)
		{
			return Error.Failure(
				"Undo.InvalidPath",
				"An empty property path cannot be written"
			);
		}

		if (!TryNavigateToParent(node, path, out var parent))
		{
			return Error.Failure(
				"Undo.TargetMissing",
				"The target property no longer exists"
			);
		}

		var step = path[^1];

		if (step.Property != null && parent is JsonObject obj)
		{
			if (slot.Present)
			{
				obj[step.Property] = slot.Value?.DeepClone();
			}
			else
			{
				obj.Remove(step.Property);
			}

			return Result.Success;
		}

		if (step.Index != null && parent is JsonArray array)
		{
			var index = step.Index.Value;
			if (index < 0 || index >= array.Count)
			{
				return Error.Failure(
					"Undo.TargetMissing",
					$"Array element {index} no longer exists"
				);
			}

			if (!slot.Present)
			{
				return Error.Failure(
					"Undo.InvalidPath",
					$"Array element {index} cannot be removed through a value slot"
				);
			}

			array[index] = slot.Value?.DeepClone();
			return Result.Success;
		}

		return Error.Failure(
			"Undo.InvalidPath",
			"The target path does not match the document structure"
		);
	}


	public static JsonValueSlot ReadSlot(
		AssetDocument document,
		ValueTarget target,
		out ErrorOr<JsonObject> resolved
	)
	{
		resolved = ResolveNode(document, target);
		if (resolved.IsError) return JsonValueSlot.Absent;

		return ReadSlot(resolved.Value, target.Path);
	}


	private static bool TryNavigateToParent(
		JsonObject node,
		JsonPathStep[] path,
		out JsonNode? parent
	)
	{
		JsonNode? current = node;

		for (var i = 0; i < path.Length - 1; i++)
		{
			current = Navigate(current, path[i]);
			if (current == null) break;
		}

		parent = current;
		return parent != null;
	}


	private static JsonNode? Navigate(JsonNode? node, JsonPathStep step)
	{
		if (step.Property != null && node is JsonObject obj)
		{
			return obj[step.Property];
		}

		if (step.Index != null && node is JsonArray array)
		{
			var index = step.Index.Value;
			return index >= 0 && index < array.Count ? array[index] : null;
		}

		return null;
	}


	private static JsonValueSlot ReadFinal(JsonNode parent, JsonPathStep step)
	{
		if (step.Property != null && parent is JsonObject obj)
		{
			return obj.ContainsKey(step.Property)
				? JsonValueSlot.Of(obj[step.Property])
				: JsonValueSlot.Absent;
		}

		if (step.Index != null && parent is JsonArray array)
		{
			var index = step.Index.Value;
			return index >= 0 && index < array.Count
				? JsonValueSlot.Of(array[index])
				: JsonValueSlot.Absent;
		}

		return JsonValueSlot.Absent;
	}


	private static bool TryFindEntity(
		JsonArray children,
		Guid? parentEntityId,
		Guid entityId,
		out EntityLocation location
	)
	{
		for (var index = 0; index < children.Count; index++)
		{
			if (children[index] is not JsonObject node) continue;

			if (PrefabDocument.ReadId(node) == entityId)
			{
				location = new EntityLocation(node, children, index, parentEntityId);
				return true;
			}

			if (node[PrefabConventions.Children] is JsonArray nested &&
				TryFindEntity(nested, PrefabDocument.ReadId(node), entityId, out location))
			{
				return true;
			}
		}

		location = null!;
		return false;
	}
}

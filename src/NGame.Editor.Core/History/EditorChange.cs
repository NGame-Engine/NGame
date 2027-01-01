using System.Text.Json.Nodes;
using ErrorOr;
using NGame.Assets;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.Prefabs;

namespace NGame.Editor.Core.History;



public interface IEditorChange
{
	ErrorOr<DocumentChange> Apply(AssetDocument document);

	ErrorOr<DocumentChange> Revert(AssetDocument document);

	bool TryMergeAfter(IEditorChange next, out IEditorChange merged);
}



public sealed class SetValueChange(
	ValueTarget target,
	JsonValueSlot before,
	JsonValueSlot after
) : IEditorChange
{
	public ValueTarget Target { get; } = target;
	public JsonValueSlot Before { get; } = before;
	public JsonValueSlot After { get; } = after;


	public ErrorOr<DocumentChange> Apply(AssetDocument document) =>
		JsonTargetResolver
			.WriteSlot(document, Target, After)
			.Then(_ => DocumentChange.Value(Target.EntityId));


	public ErrorOr<DocumentChange> Revert(AssetDocument document) =>
		JsonTargetResolver
			.WriteSlot(document, Target, Before)
			.Then(_ => DocumentChange.Value(Target.EntityId));


	public bool TryMergeAfter(IEditorChange next, out IEditorChange merged)
	{
		if (next is SetValueChange other && Target.Matches(other.Target))
		{
			merged = new SetValueChange(Target, Before, other.After);
			return true;
		}

		merged = this;
		return false;
	}
}



public sealed class EntityNodeChange : IEditorChange
{
	public Guid? ParentEntityId { get; }
	public int Index { get; }
	public Guid EntityId { get; }
	public JsonObject Node { get; }
	public bool Added { get; }
	public bool CreatedChildrenProperty { get; }


	public EntityNodeChange(
		Guid? parentEntityId,
		int index,
		Guid entityId,
		JsonObject node,
		bool added,
		bool createdChildrenProperty
	)
	{
		ParentEntityId = parentEntityId;
		Index = index;
		EntityId = entityId;
		Node = node;
		Added = added;
		CreatedChildrenProperty = createdChildrenProperty;
	}


	public ErrorOr<DocumentChange> Apply(AssetDocument document) =>
		Added ? Insert(document) : Remove(document);


	public ErrorOr<DocumentChange> Revert(AssetDocument document) =>
		Added ? Remove(document) : Insert(document);


	public bool TryMergeAfter(IEditorChange next, out IEditorChange merged)
	{
		merged = this;
		return false;
	}


	private ErrorOr<DocumentChange> Insert(AssetDocument document)
	{
		var parentResult = GetParent(document);
		if (parentResult.IsError) return parentResult.Errors;

		var parent = parentResult.Value;
		var children = PrefabDocument.GetOrAddArray(parent.Node, PrefabConventions.Children);
		var index = Math.Clamp(Index, 0, children.Count);
		children.Insert(index, Node.DeepClone());

		return DocumentChange.EntityStructure(ParentEntityId, EntityId);
	}


	private ErrorOr<DocumentChange> Remove(AssetDocument document)
	{
		var parentResult = GetParent(document);
		if (parentResult.IsError) return parentResult.Errors;

		var parent = parentResult.Value;
		if (parent.Node[PrefabConventions.Children] is not JsonArray children ||
			Index < 0 ||
			Index >= children.Count ||
			children[Index] is not JsonObject node ||
			PrefabDocument.ReadId(node) != EntityId)
		{
			return Error.Failure(
				"Undo.TargetMissing",
				$"Entity '{EntityId}' is not at position {Index}"
			);
		}

		children.RemoveAt(Index);

		if (CreatedChildrenProperty && children.Count == 0)
		{
			parent.Node.Remove(PrefabConventions.Children);
		}

		return DocumentChange.EntityStructure(ParentEntityId, EntityId);
	}


	private ErrorOr<ParentNode> GetParent(AssetDocument document)
	{
		if (ParentEntityId == null) return new ParentNode(document.Root);

		return JsonTargetResolver
			.FindEntity(document, ParentEntityId.Value)
			.Then(location => new ParentNode(location.Node));
	}


	private sealed record ParentNode(JsonObject Node);
}



public sealed class ComponentNodeChange : IEditorChange
{
	public Guid EntityId { get; }
	public int Index { get; }
	public string Discriminator { get; }
	public JsonObject Node { get; }
	public bool Added { get; }
	public bool CreatedComponentsProperty { get; }


	public ComponentNodeChange(
		Guid entityId,
		int index,
		string discriminator,
		JsonObject node,
		bool added,
		bool createdComponentsProperty
	)
	{
		EntityId = entityId;
		Index = index;
		Discriminator = discriminator;
		Node = node;
		Added = added;
		CreatedComponentsProperty = createdComponentsProperty;
	}


	public ErrorOr<DocumentChange> Apply(AssetDocument document) =>
		Added ? Insert(document) : Remove(document);


	public ErrorOr<DocumentChange> Revert(AssetDocument document) =>
		Added ? Remove(document) : Insert(document);


	public bool TryMergeAfter(IEditorChange next, out IEditorChange merged)
	{
		merged = this;
		return false;
	}


	private ErrorOr<DocumentChange> Insert(AssetDocument document)
	{
		var entityResult = FindEntity(document);
		if (entityResult.IsError) return entityResult.Errors;

		var entity = entityResult.Value;
		var components = PrefabDocument.GetOrAddArray(
			entity,
			PrefabConventions.Components
		);
		var index = Math.Clamp(Index, 0, components.Count);
		components.Insert(index, Node.DeepClone());

		return DocumentChange.ComponentStructure(EntityId);
	}


	private ErrorOr<DocumentChange> Remove(AssetDocument document)
	{
		var entityResult = FindEntity(document);
		if (entityResult.IsError) return entityResult.Errors;

		var entity = entityResult.Value;
		if (entity[PrefabConventions.Components] is not JsonArray components ||
			Index < 0 ||
			Index >= components.Count ||
			components[Index] is not JsonObject node ||
			node[AssetConventions.ComponentTypePropertyName]?.GetValue<string>() !=
			Discriminator)
		{
			return Error.Failure(
				"Undo.TargetMissing",
				$"Component '{Discriminator}' of entity '{EntityId}' is not at position {Index}"
			);
		}

		components.RemoveAt(Index);

		if (CreatedComponentsProperty && components.Count == 0)
		{
			entity.Remove(PrefabConventions.Components);
		}

		return DocumentChange.ComponentStructure(EntityId);
	}


	private ErrorOr<JsonObject> FindEntity(AssetDocument document) =>
		JsonTargetResolver
			.FindEntity(document, EntityId)
			.Then(location => location.Node);
}

using System.Text.Json.Nodes;
using ErrorOr;
using Microsoft.Extensions.Logging;
using NGame.Assets;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.Persistence;
using NGame.Editor.Core.Prefabs;

namespace NGame.Editor.Core.History;



public interface IEditorHistory
{
	bool CanUndo { get; }
	bool CanRedo { get; }
	string? UndoDescription { get; }
	string? RedoDescription { get; }

	event Action? Changed;
	event Action<AssetDocument>? Navigated;

	void Undo();
	void Redo();
	void FlushPending();
	void Clear();
	void ClearForDocument(AssetDocument document);
}



public interface IEditorMutations
{
	ErrorOr<Success> SetValue(
		AssetDocument document,
		ValueTarget target,
		string description,
		Func<ErrorOr<Success>> mutate,
		string? coalesceKey = null
	);

	ErrorOr<Success> SetEntityName(
		PrefabDocument prefab,
		Guid entityId,
		string name,
		string? coalesceKey = null
	);

	ErrorOr<Success> AddEntity(
		PrefabDocument prefab,
		Guid? parentEntityId,
		string name
	);

	ErrorOr<Success> RemoveEntity(PrefabDocument prefab, Guid entityId);

	ErrorOr<Success> AddComponent(
		PrefabDocument prefab,
		Guid entityId,
		string discriminator
	);

	ErrorOr<Success> RemoveComponent(
		PrefabDocument prefab,
		Guid entityId,
		int componentIndex
	);

	void FlushPending();
}



public sealed class EditorHistory(
	IDocumentPersistence? persistence = null,
	ILogger<EditorHistory>? logger = null
) : IEditorHistory, IEditorMutations
{
	private const int MaxDepth = 100;

	private readonly List<HistoryEntry> _undo = [];
	private readonly List<HistoryEntry> _redo = [];
	private HistoryEntry? _pendingCoalesce;


	public bool CanUndo => _undo.Count > 0;
	public bool CanRedo => _redo.Count > 0;
	public string? UndoDescription => _undo.LastOrDefault()?.Description;
	public string? RedoDescription => _redo.LastOrDefault()?.Description;

	public event Action? Changed;
	public event Action<AssetDocument>? Navigated;


	public ErrorOr<Success> SetValue(
		AssetDocument document,
		ValueTarget target,
		string description,
		Func<ErrorOr<Success>> mutate,
		string? coalesceKey = null
	)
	{
		PrepareForMutation(document, coalesceKey);

		var resolved = JsonTargetResolver.ResolveNode(document, target);
		if (resolved.IsError) return resolved.Errors;

		var resolvedNode = resolved.Value;
		var before = JsonTargetResolver.ReadSlot(resolvedNode, target.Path);
		var beforeRevision = document.CurrentRevision;

		var mutation = mutate();
		if (mutation.IsError) return mutation;

		var after = JsonTargetResolver.ReadSlot(resolvedNode, target.Path);
		if (SlotsEqual(before, after)) return Result.Success;

		var change = new SetValueChange(target, before, after);
		var scope = DocumentChange.Value(target.EntityId);
		var afterRevision = document.MarkChanged(scope);

		RecordChange(
			document,
			description,
			change,
			beforeRevision,
			afterRevision,
			coalesceKey
		);

		return Result.Success;
	}


	public ErrorOr<Success> SetEntityName(
		PrefabDocument prefab,
		Guid entityId,
		string name,
		string? coalesceKey = null
	)
	{
		var resolved = JsonTargetResolver.ResolveNode(
			prefab.Document,
			new ValueTarget(
				entityId,
				null,
				null,
				[JsonPathStep.ForProperty(PrefabConventions.Name)]
			)
		);

		if (resolved.IsError) return resolved.Errors;

		var entityNode = resolved.Value;

		return SetValue(
			prefab.Document,
			new ValueTarget(
				entityId,
				null,
				null,
				[JsonPathStep.ForProperty(PrefabConventions.Name)]
			),
			"Rename Entity",
			() =>
			{
				entityNode[PrefabConventions.Name] = name;
				return Result.Success;
			},
			coalesceKey
		);
	}


	public ErrorOr<Success> AddEntity(
		PrefabDocument prefab,
		Guid? parentEntityId,
		string name
	)
	{
		var document = prefab.Document;
		PrepareForMutation(document, null);

		var parentResult = ResolveParentNode(document, parentEntityId);
		if (parentResult.IsError) return parentResult.Errors;

		var parent = parentResult.Value;
		var beforeRevision = document.CurrentRevision;
		var hadChildren = parent[PrefabConventions.Children] is JsonArray;
		var children = PrefabDocument.GetOrAddArray(parent, PrefabConventions.Children);
		var index = children.Count;
		var node = prefab.CreateEntityNode(name);
		var entityId = PrefabDocument.ReadId(node);
		children.Add(node);

		var scope = DocumentChange.EntityStructure(parentEntityId, entityId);
		var afterRevision = document.MarkChanged(scope);
		var change = new EntityNodeChange(
			parentEntityId,
			index,
			entityId,
			node.DeepClone().AsObject(),
			true,
			!hadChildren
		);

		RecordChange(document, "Add Entity", change, beforeRevision, afterRevision, null);
		return Result.Success;
	}


	public ErrorOr<Success> RemoveEntity(PrefabDocument prefab, Guid entityId)
	{
		var document = prefab.Document;
		PrepareForMutation(document, null);

		var locationResult = JsonTargetResolver.FindEntity(document, entityId);
		if (locationResult.IsError) return locationResult.Errors;

		var location = locationResult.Value;
		var beforeRevision = document.CurrentRevision;
		var node = location.Node.DeepClone().AsObject();
		location.ParentArray.RemoveAt(location.Index);

		var scope = DocumentChange.EntityStructure(
			location.ParentEntityId,
			entityId
		);
		var afterRevision = document.MarkChanged(scope);
		var change = new EntityNodeChange(
			location.ParentEntityId,
			location.Index,
			entityId,
			node,
			false,
			false
		);

		RecordChange(document, "Delete Entity", change, beforeRevision, afterRevision, null);
		return Result.Success;
	}


	public ErrorOr<Success> AddComponent(
		PrefabDocument prefab,
		Guid entityId,
		string discriminator
	)
	{
		var document = prefab.Document;
		PrepareForMutation(document, null);

		var entityResult = JsonTargetResolver.FindEntity(document, entityId);
		if (entityResult.IsError) return entityResult.Errors;

		var entity = entityResult.Value.Node;
		var beforeRevision = document.CurrentRevision;
		var hadComponents = entity[PrefabConventions.Components] is JsonArray;
		var components = PrefabDocument.GetOrAddArray(
			entity,
			PrefabConventions.Components
		);
		var index = components.Count;
		var node = prefab.CreateComponentNode(discriminator);
		components.Add(node);

		var scope = DocumentChange.ComponentStructure(entityId);
		var afterRevision = document.MarkChanged(scope);
		var change = new ComponentNodeChange(
			entityId,
			index,
			discriminator,
			node.DeepClone().AsObject(),
			true,
			!hadComponents
		);

		RecordChange(document, "Add Component", change, beforeRevision, afterRevision, null);
		return Result.Success;
	}


	public ErrorOr<Success> RemoveComponent(
		PrefabDocument prefab,
		Guid entityId,
		int componentIndex
	)
	{
		var document = prefab.Document;
		PrepareForMutation(document, null);

		var entityResult = JsonTargetResolver.FindEntity(document, entityId);
		if (entityResult.IsError) return entityResult.Errors;

		var entity = entityResult.Value.Node;
		if (entity[PrefabConventions.Components] is not JsonArray components ||
			componentIndex < 0 ||
			componentIndex >= components.Count ||
			components[componentIndex] is not JsonObject node)
		{
			return Error.Failure(
				"Undo.TargetMissing",
				$"Component {componentIndex} of entity '{entityId}' no longer exists"
			);
		}

		var discriminator =
			node[AssetConventions.ComponentTypePropertyName]?.GetValue<string>() ?? "";
		var beforeRevision = document.CurrentRevision;
		var clone = node.DeepClone().AsObject();
		components.RemoveAt(componentIndex);

		var scope = DocumentChange.ComponentStructure(entityId);
		var afterRevision = document.MarkChanged(scope);
		var change = new ComponentNodeChange(
			entityId,
			componentIndex,
			discriminator,
			clone,
			false,
			false
		);

		RecordChange(
			document,
			"Remove Component",
			change,
			beforeRevision,
			afterRevision,
			null
		);
		return Result.Success;
	}


	public void Undo()
	{
		_pendingCoalesce = null;

		if (_undo.Count == 0) return;

		var entry = _undo[^1];
		_undo.RemoveAt(_undo.Count - 1);

		var result = entry.Change.Revert(entry.Document);
		if (result.IsError)
		{
			HandleApplyError(entry, result.Errors);
			return;
		}

		entry.Document.RestoreRevision(entry.BeforeRevision, result.Value);
		_redo.Add(entry);
		persistence?.ScheduleSave(entry.Document);
		NotifyChanged();
		Navigated?.Invoke(entry.Document);
	}


	public void Redo()
	{
		_pendingCoalesce = null;

		if (_redo.Count == 0) return;

		var entry = _redo[^1];
		_redo.RemoveAt(_redo.Count - 1);

		var result = entry.Change.Apply(entry.Document);
		if (result.IsError)
		{
			HandleApplyError(entry, result.Errors);
			return;
		}

		entry.Document.RestoreRevision(entry.AfterRevision, result.Value);
		_undo.Add(entry);
		persistence?.ScheduleSave(entry.Document);
		NotifyChanged();
		Navigated?.Invoke(entry.Document);
	}


	public void FlushPending()
	{
		var pending = _pendingCoalesce;
		_pendingCoalesce = null;

		if (pending != null) persistence?.ScheduleSave(pending.Document);
	}


	public void Clear()
	{
		_undo.Clear();
		_redo.Clear();
		_pendingCoalesce = null;
		NotifyChanged();
	}


	public void ClearForDocument(AssetDocument document)
	{
		_undo.RemoveAll(x => ReferenceEquals(x.Document, document));
		_redo.RemoveAll(x => ReferenceEquals(x.Document, document));

		if (_pendingCoalesce != null &&
			ReferenceEquals(_pendingCoalesce.Document, document))
		{
			_pendingCoalesce = null;
		}

		NotifyChanged();
	}


	private void PrepareForMutation(AssetDocument document, string? coalesceKey)
	{
		if (_pendingCoalesce == null) return;

		var canMerge =
			coalesceKey != null &&
			_pendingCoalesce.CoalesceKey == coalesceKey &&
			ReferenceEquals(_pendingCoalesce.Document, document) &&
			_undo.Count > 0 &&
			ReferenceEquals(_undo[^1], _pendingCoalesce);

		if (!canMerge) FlushPending();
	}


	private void RecordChange(
		AssetDocument document,
		string description,
		IEditorChange change,
		long beforeRevision,
		long afterRevision,
		string? coalesceKey
	)
	{
		if (coalesceKey != null &&
			_pendingCoalesce != null &&
			_pendingCoalesce.CoalesceKey == coalesceKey &&
			ReferenceEquals(_pendingCoalesce.Document, document) &&
			_undo.Count > 0 &&
			ReferenceEquals(_undo[^1], _pendingCoalesce) &&
			_pendingCoalesce.Change.TryMergeAfter(change, out var merged))
		{
			_pendingCoalesce.Change = merged;
			_pendingCoalesce.AfterRevision = afterRevision;
			NotifyChanged();
			return;
		}

		FlushPending();
		_redo.Clear();

		var entry = new HistoryEntry(
			document,
			description,
			change,
			beforeRevision,
			afterRevision,
			coalesceKey
		);

		_undo.Add(entry);
		if (_undo.Count > MaxDepth) _undo.RemoveAt(0);

		if (coalesceKey != null)
		{
			_pendingCoalesce = entry;
		}
		else
		{
			persistence?.ScheduleSave(document);
		}

		NotifyChanged();
	}


	private void HandleApplyError(HistoryEntry entry, List<Error> errors)
	{
		logger?.LogError(
			"Unable to apply editor change '{Description}' to {Path}: {Errors}",
			entry.Description,
			entry.Document.Source.FilePath,
			string.Join(", ", errors.Select(x => x.Description))
		);

		ClearForDocument(entry.Document);
	}


	private void NotifyChanged() => Changed?.Invoke();


	private static bool SlotsEqual(JsonValueSlot first, JsonValueSlot second) =>
		first.Present == second.Present &&
		JsonNode.DeepEquals(first.Value, second.Value);


	private static ErrorOr<JsonObject> ResolveParentNode(
		AssetDocument document,
		Guid? parentEntityId
	)
	{
		if (parentEntityId == null) return document.Root;

		return JsonTargetResolver
			.FindEntity(document, parentEntityId.Value)
			.Then(location => location.Node);
	}


	private sealed class HistoryEntry(
		AssetDocument document,
		string description,
		IEditorChange change,
		long beforeRevision,
		long afterRevision,
		string? coalesceKey
	)
	{
		public AssetDocument Document { get; } = document;
		public string Description { get; } = description;
		public IEditorChange Change { get; set; } = change;
		public long BeforeRevision { get; } = beforeRevision;
		public long AfterRevision { get; set; } = afterRevision;
		public string? CoalesceKey { get; } = coalesceKey;
	}
}

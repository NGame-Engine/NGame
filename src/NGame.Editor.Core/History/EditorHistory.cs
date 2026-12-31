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
	Task UndoAsync();
	Task RedoAsync();
	void RecordFileOperation(string description, IFileHistoryOperation operation);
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


	public void Undo() => UndoAsync().GetAwaiter().GetResult();


	public async Task UndoAsync()
	{
		_pendingCoalesce = null;

		if (_undo.Count == 0) return;

		var entry = _undo[^1];

		if (entry.FileOperation != null)
		{
			var outcome = await entry.FileOperation.UndoAsync();
			if (outcome.IsError)
			{
				HandleFileOperationError(entry, "undo", outcome.Errors);
				return;
			}

			if (outcome.Value == FileHistoryOutcome.Cancelled) return;

			_undo.RemoveAt(_undo.Count - 1);
			_redo.Add(entry);
			NotifyChanged();
			return;
		}

		_undo.RemoveAt(_undo.Count - 1);
		var document = entry.Document!;
		var result = entry.Change!.Revert(document);
		if (result.IsError)
		{
			HandleApplyError(entry, result.Errors);
			return;
		}

		document.RestoreRevision(entry.BeforeRevision, result.Value);
		_redo.Add(entry);
		persistence?.ScheduleSave(document);
		NotifyChanged();
		Navigated?.Invoke(document);
	}


	public void Redo() => RedoAsync().GetAwaiter().GetResult();


	public async Task RedoAsync()
	{
		_pendingCoalesce = null;

		if (_redo.Count == 0) return;

		var entry = _redo[^1];

		if (entry.FileOperation != null)
		{
			var outcome = await entry.FileOperation.RedoAsync();
			if (outcome.IsError)
			{
				HandleFileOperationError(entry, "redo", outcome.Errors);
				return;
			}

			if (outcome.Value == FileHistoryOutcome.Cancelled) return;

			_redo.RemoveAt(_redo.Count - 1);
			_undo.Add(entry);
			NotifyChanged();
			return;
		}

		_redo.RemoveAt(_redo.Count - 1);
		var document = entry.Document!;
		var result = entry.Change!.Apply(document);
		if (result.IsError)
		{
			HandleApplyError(entry, result.Errors);
			return;
		}

		document.RestoreRevision(entry.AfterRevision, result.Value);
		_undo.Add(entry);
		persistence?.ScheduleSave(document);
		NotifyChanged();
		Navigated?.Invoke(document);
	}


	public void RecordFileOperation(string description, IFileHistoryOperation operation)
	{
		FlushPending();

		DisposeRedo();

		var entry = new HistoryEntry(description, operation);
		_undo.Add(entry);
		if (_undo.Count > MaxDepth)
		{
			_undo[0].FileOperation?.Dispose();
			_undo.RemoveAt(0);
		}

		NotifyChanged();
	}


	public void FlushPending()
	{
		var pending = _pendingCoalesce;
		_pendingCoalesce = null;

		if (pending != null) persistence?.ScheduleSave(pending.Document!);
	}


	public void Clear()
	{
		foreach (var entry in _undo) entry.FileOperation?.Dispose();
		foreach (var entry in _redo) entry.FileOperation?.Dispose();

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
		var pending = _pendingCoalesce;
		if (coalesceKey != null &&
			pending != null &&
			pending.CoalesceKey == coalesceKey &&
			ReferenceEquals(pending.Document, document) &&
			_undo.Count > 0 &&
			ReferenceEquals(_undo[^1], pending) &&
			pending.Change!.TryMergeAfter(change, out var merged))
		{
			pending.Change = merged;
			pending.AfterRevision = afterRevision;
			NotifyChanged();
			return;
		}

		FlushPending();
		DisposeRedo();

		var entry = new HistoryEntry(
			document,
			description,
			change,
			beforeRevision,
			afterRevision,
			coalesceKey
		);

		_undo.Add(entry);
		if (_undo.Count > MaxDepth)
		{
			_undo[0].FileOperation?.Dispose();
			_undo.RemoveAt(0);
		}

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
		var document = entry.Document!;
		logger?.LogError(
			"Unable to apply editor change '{Description}' to {Path}: {Errors}",
			entry.Description,
			document.Source.FilePath,
			string.Join(", ", errors.Select(x => x.Description))
		);

		ClearForDocument(document);
	}


	private void HandleFileOperationError(
		HistoryEntry entry,
		string action,
		List<Error> errors
	) =>
		logger?.LogError(
			"Unable to {Action} editor file operation '{Description}': {Errors}",
			action,
			entry.Description,
			string.Join(", ", errors.Select(x => x.Description))
		);


	private void DisposeRedo()
	{
		foreach (var entry in _redo) entry.FileOperation?.Dispose();
		_redo.Clear();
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


	private sealed class HistoryEntry
	{
		public AssetDocument? Document { get; }
		public string Description { get; }
		public IEditorChange? Change { get; set; }
		public IFileHistoryOperation? FileOperation { get; }
		public long BeforeRevision { get; }
		public long AfterRevision { get; set; }
		public string? CoalesceKey { get; }


		public HistoryEntry(
			AssetDocument document,
			string description,
			IEditorChange change,
			long beforeRevision,
			long afterRevision,
			string? coalesceKey
		)
		{
			Document = document;
			Description = description;
			Change = change;
			BeforeRevision = beforeRevision;
			AfterRevision = afterRevision;
			CoalesceKey = coalesceKey;
		}


		public HistoryEntry(string description, IFileHistoryOperation operation)
		{
			Description = description;
			FileOperation = operation;
		}
	}
}

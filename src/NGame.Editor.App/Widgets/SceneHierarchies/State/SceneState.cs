using DynamicData.Binding;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.Prefabs;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.State;



public class SceneState : ReactiveObject
{
	public PrefabDocument? Document { get; private set; }

	public ObservableCollectionExtended<EntityState> SceneEntities { get; } = [];

	public event Action? SceneChanged;
	public event Action? ComponentsChanged;


	private readonly Dictionary<Guid, EntityState> _entitiesById = [];
	private PrefabDocument? _watchedDocument;


	public bool ContainsEntity(Guid entityId) => _entitiesById.ContainsKey(entityId);


	public EntityState? FindEntity(Guid entityId) =>
		_entitiesById.GetValueOrDefault(entityId);


	public void Load(PrefabDocument document)
	{
		if (_watchedDocument != null)
		{
			_watchedDocument.StructureChanged -= Reconcile;
			_watchedDocument.Document.ScopedChanged -= OnScopedChanged;
		}

		Document = document;
		_watchedDocument = document;
		document.StructureChanged += Reconcile;
		document.Document.ScopedChanged += OnScopedChanged;

		Reconcile();
	}


	public void Clear()
	{
		if (_watchedDocument != null)
		{
			_watchedDocument.StructureChanged -= Reconcile;
			_watchedDocument.Document.ScopedChanged -= OnScopedChanged;
			_watchedDocument = null;
		}

		Document = null;
		SceneEntities.Clear();
		_entitiesById.Clear();
		SceneChanged?.Invoke();
	}


	private void OnScopedChanged(DocumentChange change)
	{
		var document = Document;
		if (document == null) return;

		switch (change.Kind)
		{
			case DocumentChangeKind.Value:
				if (change.EntityId is not { } entityId ||
					!_entitiesById.TryGetValue(entityId, out var entity)) return;

				entity.Refresh();
				SceneChanged?.Invoke();
				return;

			case DocumentChangeKind.EntityStructure:
				ReconcileEntityStructure(document, change);
				SceneChanged?.Invoke();
				return;

			case DocumentChangeKind.ComponentStructure:
				if (change.EntityId is not { } componentEntityId ||
					!_entitiesById.TryGetValue(componentEntityId, out var componentEntity))
				{
					return;
				}

				var componentSource = FindSourceEntity(
					document.Entities,
					componentEntityId
				);

				if (componentSource == null) return;

				ReconcileComponents(componentEntity.Components, componentSource.Components);
				SceneChanged?.Invoke();
				ComponentsChanged?.Invoke();
				return;

			case DocumentChangeKind.Asset:
				return;
		}
	}


	private void ReconcileEntityStructure(
		PrefabDocument document,
		DocumentChange change
	)
	{
		if (change.ParentEntityId == null)
		{
			ReconcileEntities(SceneEntities, document.Entities);
			return;
		}

		if (!_entitiesById.TryGetValue(change.ParentEntityId.Value, out var parent)) return;

		var source = FindSourceEntity(document.Entities, change.ParentEntityId.Value);
		if (source == null) return;

		ReconcileEntities(parent.Children, source.Children);
	}


	private void Reconcile()
	{
		var document = Document;
		if (document == null) return;

		ReconcileEntities(SceneEntities, document.Entities);
		SceneChanged?.Invoke();
	}


	// Reconcile by identity instead of clearing and rebuilding, so surviving
	// EntityState instances (and the node view models bound to them) keep their
	// identity across structure changes.
	private void ReconcileEntities(
		ObservableCollectionExtended<EntityState> target,
		IReadOnlyList<PrefabEntity> source
	)
	{
		for (var i = target.Count - 1; i >= 0; i--)
		{
			if (source.All(entity => entity.Id != target[i].Id))
			{
				RemoveFromMap(target[i]);
				target.RemoveAt(i);
			}
		}

		for (var i = 0; i < source.Count; i++)
		{
			var entity = source[i];
			var state = target.FirstOrDefault(x => x.Id == entity.Id);

			if (state == null)
			{
				target.Insert(i, Map(entity));
				continue;
			}

			_entitiesById[entity.Id] = state;
			ReconcileEntities(state.Children, entity.Children);
			ReconcileComponents(state.Components, entity.Components);

			var currentIndex = target.IndexOf(state);
			if (currentIndex != i) target.Move(currentIndex, i);
		}
	}


	private void ReconcileComponents(
		ObservableCollectionExtended<ComponentState> target,
		IReadOnlyList<PrefabComponent> source
	)
	{
		for (var i = target.Count - 1; i >= 0; i--)
		{
			if (source.All(component => component.Node != target[i].Component.Node))
			{
				target.RemoveAt(i);
			}
		}

		for (var i = 0; i < source.Count; i++)
		{
			var component = source[i];
			var state = target.FirstOrDefault(x => x.Component.Node == component.Node);

			if (state == null)
			{
				var type = Document?.Types.FindComponentType(component.Discriminator);
				var name = type?.Name ?? component.Discriminator;
				target.Insert(i, new ComponentState(component, name));
				continue;
			}

			var currentIndex = target.IndexOf(state);
			if (currentIndex != i) target.Move(currentIndex, i);
		}
	}


	private EntityState Map(PrefabEntity entity)
	{
		var state = new EntityState(entity);
		_entitiesById[entity.Id] = state;

		state.Components.AddRange(
			entity.Components.Select(component =>
			{
				var type = Document?.Types.FindComponentType(component.Discriminator);
				var name = type?.Name ?? component.Discriminator;

				return new ComponentState(component, name);
			})
		);

		state.Children.AddRange(entity.Children.Select(Map));

		return state;
	}


	private void RemoveFromMap(EntityState state)
	{
		_entitiesById.Remove(state.Id);

		foreach (var child in state.Children)
		{
			RemoveFromMap(child);
		}
	}


	private static PrefabEntity? FindSourceEntity(
		IReadOnlyList<PrefabEntity> entities,
		Guid id
	)
	{
		foreach (var entity in entities)
		{
			if (entity.Id == id) return entity;

			var child = FindSourceEntity(entity.Children, id);
			if (child != null) return child;
		}

		return null;
	}
}

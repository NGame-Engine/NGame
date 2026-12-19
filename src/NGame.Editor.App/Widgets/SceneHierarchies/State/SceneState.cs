using System;
using System.Linq;
using DynamicData.Binding;
using NGame.Editor.Core.Prefabs;
using NGame.Engine;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.State;



public class SceneState : ReactiveObject
{
	public PrefabDocument? Document { get; private set; }

	public ObservableCollectionExtended<EntityState> SceneEntities { get; } = [];

	public event Action? SceneChanged;


	private PrefabDocument? _watchedDocument;


	public void Load(PrefabDocument document)
	{
		if (_watchedDocument != null)
		{
			_watchedDocument.StructureChanged -= Reconcile;
			_watchedDocument.Document.Changed -= OnDocumentChanged;
		}

		Document = document;
		_watchedDocument = document;
		document.StructureChanged += Reconcile;
		document.Document.Changed += OnDocumentChanged;

		Reconcile();
	}


	public void Clear()
	{
		if (_watchedDocument != null)
		{
			_watchedDocument.StructureChanged -= Reconcile;
			_watchedDocument.Document.Changed -= OnDocumentChanged;
			_watchedDocument = null;
		}

		Document = null;
		SceneEntities.Clear();
		SceneChanged?.Invoke();
	}


	private void OnDocumentChanged()
	{
		foreach (var entity in SceneEntities)
		{
			Refresh(entity);
		}

		SceneChanged?.Invoke();
	}


	private static void Refresh(EntityState entity)
	{
		entity.Refresh();

		foreach (var child in entity.Children)
		{
			Refresh(child);
		}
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
}

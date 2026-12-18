using System;
using System.Linq;
using DynamicData.Binding;
using NGame.Editor.Core.Prefabs;
using NGame.Engine;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.State;



/// <summary>
/// The prefab the editor has open, projected into the tree the hierarchy shows.
/// </summary>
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
			_watchedDocument.StructureChanged -= Rebuild;
			_watchedDocument.Document.Changed -= OnDocumentChanged;
		}

		Document = document;
		_watchedDocument = document;
		document.StructureChanged += Rebuild;
		document.Document.Changed += OnDocumentChanged;

		Rebuild();
	}


	public void Clear()
	{
		if (_watchedDocument != null)
		{
			_watchedDocument.StructureChanged -= Rebuild;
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


	private void Rebuild()
	{
		var document = Document;
		if (document == null) return;

		SceneEntities.Clear();
		SceneEntities.AddRange(document.Entities.Select(Map));

		SceneChanged?.Invoke();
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

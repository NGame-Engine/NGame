using System;
using System.Linq;
using DynamicData.Binding;
using NGame.Editor.Core.Prefabs;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.State;



public class EntityState : ReactiveObject
{
	public PrefabEntity Entity { get; }

	public Guid Id => Entity.Id;
	public string Name => Entity.Name;
	public bool IsRecognized => Components.All(x => x.IsRecognized);

	public ObservableCollectionExtended<ComponentState> Components { get; } = [];
	public ObservableCollectionExtended<EntityState> Children { get; } = [];


	public EntityState(PrefabEntity entity)
	{
		Entity = entity;
	}


	/// <summary>
	/// Re-reads the values that can change without the tree changing shape.
	/// </summary>
	public void Refresh()
	{
		this.RaisePropertyChanged(nameof(Name));
		this.RaisePropertyChanged(nameof(IsRecognized));
	}
}

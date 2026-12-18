using System;
using System.Linq;
using DynamicData.Binding;
using NGameEditor.Core.Prefabs;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.State;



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
}

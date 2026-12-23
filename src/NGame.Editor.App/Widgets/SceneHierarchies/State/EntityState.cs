using DynamicData.Binding;
using NGame.Editor.Core.Prefabs;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.State;



public class EntityState(PrefabEntity entity) : ReactiveObject
{
	public PrefabEntity Entity { get; } = entity;

	public Guid Id => Entity.Id;
	public string Name => Entity.Name;
	public bool IsRecognized => Components.All(x => x.IsRecognized);

	public ObservableCollectionExtended<ComponentState> Components { get; } = [];
	public ObservableCollectionExtended<EntityState> Children { get; } = [];


	public void Refresh()
	{
		this.RaisePropertyChanged(nameof(Name));
		this.RaisePropertyChanged(nameof(IsRecognized));
	}
}

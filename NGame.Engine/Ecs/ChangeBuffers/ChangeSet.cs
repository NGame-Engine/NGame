using NGame.Engine;

namespace NGame.Ecs.ChangeBuffers;



internal class ChangeSet(Entity entity, bool isNew)
{
	public Entity Entity { get; } = entity;
	public bool IsNew { get; } = isNew;
	public bool DestroyEntity { get; set; }
	public Dictionary<Type, object> ComponentsToAdd { get; } = [];
	public Dictionary<Type, object> ComponentsToUpdate { get; } = [];
	public List<Type> ComponentsToDestroy { get; } = [];


	public static ChangeSet ForNewEntity(Entity entity) => new(entity, true);
	public static ChangeSet ForExistingEntity(Entity entity) => new(entity, false);


	public void AddComponents(IEnumerable<object> components)
	{
		foreach (var component in components)
		{
			ComponentsToAdd[component.GetType()] = component;
		}
	}


	public void UpdateComponent<TComponent>(TComponent component)
		where TComponent : notnull
	{
		var componentSet = IsNew ? ComponentsToAdd : ComponentsToUpdate;
		componentSet[typeof(TComponent)] = component;
	}


	public void DestroyComponent<TComponent>() =>
		ComponentsToDestroy.Add(typeof(TComponent));


	public bool TryGetComponent<TComponent>(out TComponent? component)
	{
		if (ComponentsToUpdate.TryGetValue(typeof(TComponent), out var updated))
		{
			component = (TComponent)updated;
			return true;
		}

		if (ComponentsToAdd.TryGetValue(typeof(TComponent), out var added))
		{
			component = (TComponent)added;
			return true;
		}

		component = default;
		return false;
	}
}

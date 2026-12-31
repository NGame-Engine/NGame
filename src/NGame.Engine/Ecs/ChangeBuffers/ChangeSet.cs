namespace NGame.Ecs.ChangeBuffers;



internal class ChangeSet(Guid entityId, bool isNew)
{
	public Guid EntityId { get; } = entityId;
	public bool IsNew { get; } = isNew;
	public bool DestroyEntity { get; set; }
	public Dictionary<Type, object> ComponentsToAdd { get; } = [];
	public Dictionary<Type, object> ComponentsToUpdate { get; } = [];
	public List<Type> ComponentsToDestroy { get; } = [];


	public static ChangeSet ForNewEntity(Guid entityId) => new(entityId, true);
	public static ChangeSet ForExistingEntity(Guid entityId) => new(entityId, false);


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

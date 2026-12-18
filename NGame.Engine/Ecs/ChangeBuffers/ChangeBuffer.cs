using NGame.Ecs.Worlds;

namespace NGame.Ecs.ChangeBuffers;



internal class ChangeBuffer(
	World world,
	EntityNameRegistry entityNameRegistry
)
{
	private readonly Queue<ChangeSet> _changeSets = [];
	private readonly Dictionary<Guid, ChangeSet> _changeSetsByEntity = [];


	public ChangeSet? GetOptionalChangeSet(Guid entityId) =>
		_changeSetsByEntity.GetValueOrDefault(entityId);


	public bool TryGetComponent<TComponent>(Guid entityId, out TComponent? component)
	{
		if (_changeSetsByEntity.TryGetValue(entityId, out var changeSet) &&
			changeSet.TryGetComponent(out component))
		{
			return true;
		}

		component = default;
		return false;
	}


	public IEntityBuilder AddEntity(string name)
	{
		var entityId = Guid.NewGuid();
		entityNameRegistry.Add(entityId, name);

		var changeSet = ChangeSet.ForNewEntity(entityId);
		Enqueue(changeSet);
		return new EntityBuilder(entityId, changeSet);
	}


	public void AddNewComponent<TComponent>(Guid entityId, TComponent component)
		where TComponent : notnull
	{
		var changeSet = GetChangeSet(entityId);
		var type = typeof(TComponent);
		var componentsToAdd = changeSet.ComponentsToAdd;
		if (componentsToAdd.TryAdd(type, component)) return;

		throw new InvalidOperationException(
			$"Entity {entityId} already has a pending add for component type {type}.");
	}


	public void UpdateComponent<TComponent>(Guid entityId, TComponent component)
		where TComponent : notnull
	{
		var changeSet = GetChangeSet(entityId);
		changeSet.UpdateComponent(component);
	}


	public void DestroyComponent<TComponent>(Guid entityId)
	{
		var changeSet = GetChangeSet(entityId);
		changeSet.DestroyComponent<TComponent>();
	}


	public void DestroyEntity(Guid entityId)
	{
		var changeSet = GetChangeSet(entityId);
		changeSet.DestroyEntity = true;
	}


	public void ApplyChanges()
	{
		while (_changeSets.TryDequeue(out var changeSet))
		{
			var entityId = changeSet.EntityId;
			_changeSetsByEntity.Remove(entityId);

			if (changeSet.IsNew)
			{
				world.AddNewEntity(entityId, changeSet.ComponentsToAdd);
			}
			else
			{
				world.AddNewComponents(entityId, changeSet.ComponentsToAdd);

				foreach (var (type, value) in changeSet.ComponentsToUpdate)
				{
					world.UpdateComponent(entityId, type, value);
				}
			}

			foreach (var type in changeSet.ComponentsToDestroy)
			{
				world.DestroyComponent(entityId, type);
			}

			if (changeSet.DestroyEntity)
			{
				world.DestroyEntity(entityId);
				entityNameRegistry.Remove(entityId);
			}
		}
	}


	private ChangeSet GetChangeSet(Guid entityId)
	{
		if (_changeSetsByEntity.TryGetValue(entityId, out var changeSet)) return changeSet;

		changeSet = ChangeSet.ForExistingEntity(entityId);
		Enqueue(changeSet);
		return changeSet;
	}


	private void Enqueue(ChangeSet changeSet)
	{
		_changeSets.Enqueue(changeSet);
		_changeSetsByEntity[changeSet.EntityId] = changeSet;
	}
}

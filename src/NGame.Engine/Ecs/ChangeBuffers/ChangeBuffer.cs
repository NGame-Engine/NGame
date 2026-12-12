using NGame.Ecs.Worlds;
using NGame.Engine;

namespace NGame.Ecs.ChangeBuffers;



internal class ChangeBuffer(World world)
{
	private readonly Queue<ChangeSet> _changeSets = [];
	private readonly Dictionary<Guid, ChangeSet> _changeSetsByEntity = [];


	public ChangeSet? GetOptionalChangeSet(Entity entity) =>
		_changeSetsByEntity.GetValueOrDefault(entity.Id);


	public bool TryGetComponent<TComponent>(Entity entity, out TComponent? component)
	{
		if (_changeSetsByEntity.TryGetValue(entity.Id, out var changeSet) &&
		    changeSet.TryGetComponent(out component))
		{
			return true;
		}

		component = default;
		return false;
	}


	public IEntityBuilder AddEntity(string name, Guid? prefabId)
	{
		var entity = new Entity { Name = name, PrefabId = prefabId };
		var changeSet = ChangeSet.ForNewEntity(entity);
		Enqueue(changeSet);
		return new EntityBuilder(entity, changeSet);
	}


	public void AddNewComponent<TComponent>(Entity entity, TComponent component)
		where TComponent : notnull
	{
		var changeSet = GetChangeSet(entity);
		var type = typeof(TComponent);
		var componentsToAdd = changeSet.ComponentsToAdd;
		if (componentsToAdd.TryAdd(type, component)) return;

		throw new InvalidOperationException(
			$"Entity {entity} already has a pending add for component type {type}.");
	}


	public void UpdateComponent<TComponent>(Entity entity, TComponent component)
		where TComponent : notnull
	{
		var changeSet = GetChangeSet(entity);
		changeSet.UpdateComponent(component);
	}


	public void DestroyComponent<TComponent>(Entity entity)
	{
		var changeSet = GetChangeSet(entity);
		changeSet.DestroyComponent<TComponent>();
	}


	public void DestroyEntity(Entity entity)
	{
		var changeSet = GetChangeSet(entity);
		changeSet.DestroyEntity = true;
	}


	public void ApplyChanges()
	{
		while (_changeSets.TryDequeue(out var changeSet))
		{
			var entity = changeSet.Entity;
			_changeSetsByEntity.Remove(entity.Id);

			if (changeSet.IsNew)
			{
				world.AddNewEntity(entity, changeSet.ComponentsToAdd);
			}
			else
			{
				world.AddNewComponents(entity, changeSet.ComponentsToAdd);

				foreach (var (type, value) in changeSet.ComponentsToUpdate)
				{
					world.UpdateComponent(entity, type, value);
				}
			}

			foreach (var type in changeSet.ComponentsToDestroy)
			{
				world.DestroyComponent(entity, type);
			}

			if (changeSet.DestroyEntity) world.DestroyEntity(entity);
		}
	}


	private ChangeSet GetChangeSet(Entity entity)
	{
		if (_changeSetsByEntity.TryGetValue(entity.Id, out var changeSet)) return changeSet;

		changeSet = ChangeSet.ForExistingEntity(entity);
		Enqueue(changeSet);
		return changeSet;
	}


	private void Enqueue(ChangeSet changeSet)
	{
		_changeSets.Enqueue(changeSet);
		_changeSetsByEntity[changeSet.Entity.Id] = changeSet;
	}
}

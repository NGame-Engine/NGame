using NGame.Ecs.Worlds;
using NGame.Engine;

namespace NGame.Ecs.ChangeBuffers;



internal class ChangeBuffer(World world)
{
	private readonly Queue<ChangeSet> _changeSets = [];


	public ChangeSet? GetOptionalChangeSet(Entity entity) =>
		_changeSets.FirstOrDefault(x => x.Entity == entity);


	public ComponentSet? GetComponents(Entity entity) =>
		_changeSets
			.Where(x => x.Entity == entity)
			.Select(x => x.ComponentsToAdd)
			.FirstOrDefault();


	public IEntityBuilder AddEntity(Entity key)
	{
		var changeSet = ChangeSet.Create(key);
		changeSet.CreateEntity = true;
		_changeSets.Enqueue(changeSet);
		return new EntityBuilder(key, changeSet);
	}


	public void AddNewComponent<TComponent>(Entity key, TComponent component)
		where TComponent : notnull
	{
		var changeSet = GetChangeSet(key);
		changeSet.ComponentsToAdd.Components.Add(typeof(TComponent), component);
	}


	public void AddNewComponents(Entity key, IEnumerable<object> components)
	{
		var changeSet = GetChangeSet(key);
		foreach (var component in components)
		{
			changeSet.ComponentsToAdd.AddComponent(component);
		}
	}


	public void UpdateComponent<TComponent>(Entity entity, TComponent component)
		where TComponent : notnull
	{
		var changeSet = GetChangeSet(entity);
		changeSet.ComponentsToUpdate.Add((typeof(TComponent), component));
	}


	public void DestroyComponent<TComponent>(Entity key)
	{
		var changeSet = GetChangeSet(key);
		changeSet.ComponentsToDestroy.Add(typeof(TComponent));
	}


	public void DestroyKey(Entity key)
	{
		var changeSet = GetChangeSet(key);
		changeSet.DestroyEntity = true;
	}


	public void ApplyChanges()
	{
		while (_changeSets.TryDequeue(out var changeSet))
		{
			var entity = changeSet.Entity;

			if (changeSet.DestroyEntity)
			{
				if (changeSet.CreateEntity) continue;
				world.DestroyKey(entity);
				continue;
			}


			var componentsToAdd = changeSet.ComponentsToAdd.Components;
			var componentsToUpdate = changeSet.ComponentsToUpdate;

			if (changeSet.CreateEntity)
			{
				foreach (var updateEntry in componentsToUpdate)
				{
					componentsToAdd[updateEntry.Item1] = updateEntry.Item2;
				}

				world.AddNewEntity(entity, componentsToAdd);
			}
			else
			{
				foreach (var entry in componentsToAdd)
				{
					world.AddNewComponent(entity, entry.Key, entry.Value);
				}

				foreach (var updateEntry in componentsToUpdate)
				{
					world.UpdateComponent(entity, updateEntry.Item1, updateEntry.Item2);
				}
			}


			foreach (var type in changeSet.ComponentsToDestroy)
			{
				world.DestroyComponent(entity, type);
			}
		}
	}


	private ChangeSet GetChangeSet(Entity entity)
	{
		var changeSet = _changeSets.FirstOrDefault(x => x.Entity == entity);
		if (changeSet != null) return changeSet;

		changeSet = ChangeSet.Create(entity);
		_changeSets.Enqueue(changeSet);
		return changeSet;
	}
}

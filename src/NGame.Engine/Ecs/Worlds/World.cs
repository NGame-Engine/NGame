using NGame.Ecs.ChangeBuffers;
using NGame.Ecs.Components;
using NGame.Engine;

namespace NGame.Ecs.Worlds;



internal class World(IComponentEventInvoker componentEventInvoker)
{
	private readonly Dictionary<Archetype, ChunkList> _chunkLists = [];
	private readonly Dictionary<Entity, KeyLocation> _keyLocations = [];

	private readonly Dictionary<HashSet<Type>, List<ChunkList>> _cachedQueries = [];


	public List<ChunkList> GetFittingChunkLists(Type[] componentTypes)
	{
		var existingQueryKey = _cachedQueries.Keys
			.FirstOrDefault(x => x.SetEquals(componentTypes));

		if (existingQueryKey != null) return _cachedQueries[existingQueryKey];

		var newList =
			_chunkLists
				.Where(x => x.Key.HasComponents(componentTypes))
				.Select(x => x.Value)
				.ToList();

		_cachedQueries.Add([.. componentTypes], newList);
		return newList;
	}


	public ComponentSet? GetComponents(Entity entity) =>
		_keyLocations.TryGetValue(entity, out var keyLocation)
			? keyLocation.Chunk.GetComponentSet(entity)
			: null;


	public void AddNewEntity(Entity key, Dictionary<Type, object> components)
	{
		var keyLocation = AddEntity(key, components);
		_keyLocations.Add(key, keyLocation);
		foreach (var component in components)
		{
			componentEventInvoker.InvokeAdded(key, component.Key, component.Value);
		}
	}


	public void AddNewComponent(Entity key, Type type, object component)
	{
		var keyLocation = _keyLocations[key];
		var oldChunk = keyLocation.Chunk;
		var componentSet = oldChunk.GetComponentSet(key);
		var components = componentSet.Components;
		RemoveEntity(key, keyLocation);

		components.Add(type, component);
		_keyLocations[key] = AddEntity(key, components);
		componentEventInvoker.InvokeAdded(key, type, component);
	}


	public void UpdateComponent<TComponent>(Entity entity, TComponent component)
		where TComponent : notnull
	{
		var keyLocation = _keyLocations[entity];
		keyLocation.Chunk.UpdateComponent(entity, component);
	}


	public void UpdateComponent(Entity entity, Type type, object component)
	{
		var keyLocation = _keyLocations[entity];
		keyLocation.Chunk.UpdateComponent(entity, type, component);
	}


	public void DestroyComponent(Entity key, Type type)
	{
		var keyLocation = _keyLocations[key];
		var oldChunk = keyLocation.Chunk;
		var componentSet = oldChunk.GetComponentSet(key);
		var components = componentSet.Components;
		componentEventInvoker.InvokeRemoving(key, type, components[type]);

		RemoveEntity(key, keyLocation);

		components.Remove(type);
		_keyLocations[key] = AddEntity(key, components);
	}


	public void DestroyKey(Entity key)
	{
		var keyLocation = _keyLocations[key];
		var chunk = keyLocation.Chunk;
		var componentSet = chunk.GetComponentSet(key);
		var components = componentSet.Components;

		foreach (var type in components.Keys)
		{
			componentEventInvoker.InvokeRemoving(key, type, components[type]);
		}

		_keyLocations.Remove(key);
		RemoveEntity(key, keyLocation);
	}


	private KeyLocation AddEntity(Entity key, Dictionary<Type, object> components)
	{
		var archetype = GetArchetype(components.Keys);
		var chunkList = _chunkLists[archetype];
		var chunk = chunkList.GetChunkWithSpace();
		chunk.AddKey(key, components);
		return new KeyLocation(archetype, chunk);
	}


	private void RemoveEntity(Entity key, KeyLocation keyLocation)
	{
		var chunk = keyLocation.Chunk;
		chunk.RemoveKey(key);
		if (chunk.HasKeys) return;

		var archetype = keyLocation.Archetype;
		var chunkList = _chunkLists[archetype];
		chunkList.Remove(chunk);
		if (chunkList.HasChunks) return;

		_chunkLists.Remove(archetype);
		InvalidateCachedQueries(archetype.ComponentTypes);
	}


	private Archetype GetArchetype(ICollection<Type> componentTypes)
	{
		var existingArchetype =
			_chunkLists.Keys.FirstOrDefault(x => x.HasOnlyComponents(componentTypes));
		if (existingArchetype != null) return existingArchetype;

		var newArchetype = new Archetype([.. componentTypes]);
		var chunkList = new ChunkList(newArchetype);
		_chunkLists.Add(newArchetype, chunkList);
		InvalidateCachedQueries(componentTypes);

		return newArchetype;
	}


	private void InvalidateCachedQueries(ICollection<Type> componentTypes)
	{
		var nowInvalidQueriesKeys =
			_cachedQueries
				.Keys
				.Where(x => x.Any(componentTypes.Contains));

		foreach (var invalidQueriesKey in nowInvalidQueriesKeys)
		{
			_cachedQueries.Remove(invalidQueriesKey);
		}
	}


	private readonly record struct KeyLocation(Archetype Archetype, Chunk Chunk);
}

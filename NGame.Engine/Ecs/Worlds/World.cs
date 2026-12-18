using NGame.Ecs.Components;
using NGame.Engine;

namespace NGame.Ecs.Worlds;



internal class World(
	IComponentEventHub componentEventHub,
	ITypeSetComparer typeSetComparer,
	ITypeFullNameComparer typeFullNameComparer,
	ComponentTypeRegistry componentTypeRegistry
)
{
	private readonly Dictionary<Archetype, ChunkList> _chunkLists = [];
	private readonly Dictionary<Guid, KeyLocation> _keyLocations = [];
	private readonly Dictionary<Type[], Archetype> _archetypes = new(typeSetComparer);


	public int ArchetypeVersion { get; private set; }


	/// <remarks>Adds to <c><see cref="chunkLists"/></c> in-place!</remarks>
	public void AddFittingChunkLists(Type[] componentTypes, List<ChunkList> chunkLists)
	{
		foreach (var (archetype, chunkList) in _chunkLists)
		{
			if (archetype.HasComponents(componentTypes)) chunkLists.Add(chunkList);
		}
	}


	public bool HasEntity(Entity entity) => _keyLocations.ContainsKey(entity.Id);


	public bool TryGetComponent<TComponent>(Entity entity, out TComponent component)
	{
		if (_keyLocations.TryGetValue(entity.Id, out var keyLocation))
		{
			return keyLocation.Chunk.TryGet(keyLocation.RowIndex, out component);
		}

		component = default!;
		return false;
	}


	public void AddNewEntity(Entity entity, Dictionary<Type, object> components)
	{
		var keyLocation = AddEntity(entity, components);
		_keyLocations.Add(entity.Id, keyLocation);
		foreach (var component in components)
		{
			componentEventHub.NotifyAdded(entity, component.Key, component.Value);
		}
	}


	public void AddNewComponents(
		Entity entity,
		IReadOnlyDictionary<Type, object> components
	)
	{
		if (components.Count == 0) return;

		var keyLocation = GetKeyLocation(entity);
		foreach (var type in components.Keys)
		{
			EnsureDoesNotHaveComponent(entity, type, keyLocation);
		}

		var oldArchetype = keyLocation.Archetype;

		var newTypes = new HashSet<Type>(oldArchetype.ComponentTypes);
		newTypes.UnionWith(components.Keys);

		_keyLocations[entity.Id] = MoveEntity(entity, keyLocation, newTypes, components);

		foreach (var component in components)
		{
			componentEventHub.NotifyAdded(entity, component.Key, component.Value);
		}
	}


	public void UpdateComponent<TComponent>(Entity entity, TComponent component)
		where TComponent : notnull
	{
		var keyLocation = GetKeyLocation(entity);
		EnsureHasComponent(entity, typeof(TComponent), keyLocation);
		keyLocation.Chunk.UpdateComponent(keyLocation.RowIndex, component);
	}


	public void UpdateComponent(Entity entity, Type type, object component)
	{
		var keyLocation = GetKeyLocation(entity);
		EnsureHasComponent(entity, type, keyLocation);
		keyLocation.Chunk.UpdateComponent(keyLocation.RowIndex, type, component);
	}


	public void DestroyComponent(Entity entity, Type type)
	{
		var keyLocation = GetKeyLocation(entity);
		EnsureHasComponent(entity, type, keyLocation);
		var oldChunk = keyLocation.Chunk;

		var sourceIndex = keyLocation.RowIndex;
		var component = oldChunk.GetValue(type, sourceIndex);
		componentEventHub.NotifyRemoving(entity, type, component);

		var newTypes = new HashSet<Type>(keyLocation.Archetype.ComponentTypes);
		newTypes.Remove(type);

		_keyLocations[entity.Id] = MoveEntity(entity, keyLocation, newTypes, null);
	}


	public void DestroyEntity(Entity entity)
	{
		var keyLocation = GetKeyLocation(entity);
		var chunk = keyLocation.Chunk;
		var components = chunk.GetComponents(keyLocation.RowIndex);

		foreach (var type in components.Keys)
		{
			componentEventHub.NotifyRemoving(entity, type, components[type]);
		}

		_keyLocations.Remove(entity.Id);
		RemoveEntity(keyLocation);
	}


	private KeyLocation GetKeyLocation(Entity entity)
	{
		if (_keyLocations.TryGetValue(entity.Id, out var keyLocation)) return keyLocation;

		throw new InvalidOperationException(
			$"Entity {entity} is not alive. The entity may have been destroyed or never added.");
	}


	private static void EnsureHasComponent(
		Entity entity,
		Type type,
		KeyLocation keyLocation
	)
	{
		if (!keyLocation.Archetype.ComponentTypes.Contains(type))
		{
			throw new InvalidOperationException(
				$"Entity {entity} does not have a component of type {type}.");
		}
	}


	private static void EnsureDoesNotHaveComponent(
		Entity entity,
		Type type,
		KeyLocation keyLocation
	)
	{
		if (keyLocation.Archetype.ComponentTypes.Contains(type))
		{
			throw new InvalidOperationException(
				$"Entity {entity} already has a component of type {type}.");
		}
	}


	private KeyLocation MoveEntity(
		Entity entity,
		KeyLocation keyLocation,
		ICollection<Type> newTypes,
		IReadOnlyDictionary<Type, object>? addedComponents
	)
	{
		var oldChunk = keyLocation.Chunk;

		var newArchetype = GetArchetype(newTypes);
		var newChunk = _chunkLists[newArchetype].GetChunkWithSpace();

		var sourceIndex = keyLocation.RowIndex;
		var newRowIndex =
			newChunk.TransferKeyIn(entity, oldChunk, sourceIndex, addedComponents);

		RemoveEntity(keyLocation);

		return new KeyLocation(newArchetype, newChunk, newRowIndex);
	}


	private KeyLocation AddEntity(Entity entity, Dictionary<Type, object> components)
	{
		var archetype = GetArchetype(components.Keys);
		var chunkList = _chunkLists[archetype];
		var chunk = chunkList.GetChunkWithSpace();
		var rowIndex = chunk.AddKey(entity, components);
		return new KeyLocation(archetype, chunk, rowIndex);
	}


	private void RemoveEntity(KeyLocation keyLocation)
	{
		var chunk = keyLocation.Chunk;
		var swappedEntity = chunk.RemoveKey(keyLocation.RowIndex);
		if (swappedEntity != null)
		{
			_keyLocations[swappedEntity.Id] = keyLocation with { Chunk = chunk };
		}

		if (chunk.HasKeys) return;

		var archetype = keyLocation.Archetype;
		var chunkList = _chunkLists[archetype];
		chunkList.Remove(chunk);
		if (chunkList.HasChunks) return;

		_chunkLists.Remove(archetype);
		ArchetypeVersion++;
	}


	private Archetype GetArchetype(ICollection<Type> componentTypes)
	{
		var typeSet = GetCanonicalTypeSet(componentTypes);

		if (_archetypes.TryGetValue(typeSet, out var archetype)) return archetype;

		var newArchetype = new Archetype([.. componentTypes]);
		var chunkList = new ChunkList(newArchetype, componentTypeRegistry);
		_chunkLists.Add(newArchetype, chunkList);
		_archetypes[typeSet] = newArchetype;
		ArchetypeVersion++;

		return newArchetype;
	}


	private Type[] GetCanonicalTypeSet(ICollection<Type> componentTypes)
	{
		if (componentTypes.Count == 0) return [];

		var typeSet = new Type[componentTypes.Count];
		componentTypes.CopyTo(typeSet, 0);
		Array.Sort(typeSet, typeFullNameComparer);
		return typeSet;
	}



	private readonly record struct KeyLocation(
		Archetype Archetype,
		Chunk Chunk,
		int RowIndex
	);
}

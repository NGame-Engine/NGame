using NGame.Ecs.Components;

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


	public bool HasEntity(Guid entityId) => _keyLocations.ContainsKey(entityId);


	public bool TryGetComponent<TComponent>(Guid entityId, out TComponent component)
	{
		if (_keyLocations.TryGetValue(entityId, out var keyLocation))
		{
			return keyLocation.Chunk.TryGet(keyLocation.RowIndex, out component);
		}

		component = default!;
		return false;
	}


	public void AddNewEntity(Guid entityId, Dictionary<Type, object> components)
	{
		var keyLocation = AddEntity(entityId, components);
		_keyLocations.Add(entityId, keyLocation);
		foreach (var component in components)
		{
			componentEventHub.NotifyAdded(entityId, component.Key, component.Value);
		}
	}


	public void AddNewComponents(
		Guid entityId,
		IReadOnlyDictionary<Type, object> components
	)
	{
		if (components.Count == 0) return;

		var keyLocation = GetKeyLocation(entityId);
		foreach (var type in components.Keys)
		{
			EnsureDoesNotHaveComponent(entityId, type, keyLocation);
		}

		var oldArchetype = keyLocation.Archetype;

		var newTypes = new HashSet<Type>(oldArchetype.ComponentTypes);
		newTypes.UnionWith(components.Keys);

		_keyLocations[entityId] = MoveEntity(entityId, keyLocation, newTypes, components);

		foreach (var component in components)
		{
			componentEventHub.NotifyAdded(entityId, component.Key, component.Value);
		}
	}


	public void UpdateComponent<TComponent>(Guid entityId, TComponent component)
		where TComponent : notnull
	{
		var keyLocation = GetKeyLocation(entityId);
		EnsureHasComponent(entityId, typeof(TComponent), keyLocation);
		keyLocation.Chunk.UpdateComponent(keyLocation.RowIndex, component);
	}


	public void UpdateComponent(Guid entityId, Type type, object component)
	{
		var keyLocation = GetKeyLocation(entityId);
		EnsureHasComponent(entityId, type, keyLocation);
		keyLocation.Chunk.UpdateComponent(keyLocation.RowIndex, type, component);
	}


	public void DestroyComponent(Guid entityId, Type type)
	{
		var keyLocation = GetKeyLocation(entityId);
		EnsureHasComponent(entityId, type, keyLocation);
		var oldChunk = keyLocation.Chunk;

		var sourceIndex = keyLocation.RowIndex;
		var component = oldChunk.GetValue(type, sourceIndex);
		componentEventHub.NotifyRemoving(entityId, type, component);

		var newTypes = new HashSet<Type>(keyLocation.Archetype.ComponentTypes);
		newTypes.Remove(type);

		_keyLocations[entityId] = MoveEntity(entityId, keyLocation, newTypes, null);
	}


	public void DestroyEntity(Guid entityId)
	{
		var keyLocation = GetKeyLocation(entityId);
		var chunk = keyLocation.Chunk;
		var components = chunk.GetComponents(keyLocation.RowIndex);

		foreach (var type in components.Keys)
		{
			componentEventHub.NotifyRemoving(entityId, type, components[type]);
		}

		_keyLocations.Remove(entityId);
		RemoveEntity(keyLocation);
	}


	private KeyLocation GetKeyLocation(Guid entityId)
	{
		if (_keyLocations.TryGetValue(entityId, out var keyLocation)) return keyLocation;

		throw new InvalidOperationException(
			$"Entity {entityId} is not alive. The entity may have been destroyed or never added.");
	}


	private static void EnsureHasComponent(
		Guid entityId,
		Type type,
		KeyLocation keyLocation
	)
	{
		if (!keyLocation.Archetype.ComponentTypes.Contains(type))
		{
			throw new InvalidOperationException(
				$"Entity {entityId} does not have a component of type {type}.");
		}
	}


	private static void EnsureDoesNotHaveComponent(
		Guid entityId,
		Type type,
		KeyLocation keyLocation
	)
	{
		if (keyLocation.Archetype.ComponentTypes.Contains(type))
		{
			throw new InvalidOperationException(
				$"Entity {entityId} already has a component of type {type}.");
		}
	}


	private KeyLocation MoveEntity(
		Guid entityId,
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
			newChunk.TransferKeyIn(entityId, oldChunk, sourceIndex, addedComponents);

		RemoveEntity(keyLocation);

		return new KeyLocation(newArchetype, newChunk, newRowIndex);
	}


	private KeyLocation AddEntity(
		Guid entityId,
		Dictionary<Type, object> components
	)
	{
		var archetype = GetArchetype(components.Keys);
		var chunkList = _chunkLists[archetype];
		var chunk = chunkList.GetChunkWithSpace();
		var rowIndex = chunk.AddKey(entityId, components);
		return new KeyLocation(archetype, chunk, rowIndex);
	}


	private void RemoveEntity(KeyLocation keyLocation)
	{
		var chunk = keyLocation.Chunk;
		var swappedEntityId = chunk.RemoveKey(keyLocation.RowIndex);
		if (swappedEntityId is { } swappedId)
		{
			_keyLocations[swappedId] = keyLocation with { Chunk = chunk };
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

		if (_archetypes.TryGetValue(typeSet, out var archetype) &&
			_chunkLists.ContainsKey(archetype))
		{
			return archetype;
		}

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

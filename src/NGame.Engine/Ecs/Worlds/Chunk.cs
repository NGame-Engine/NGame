using System.Diagnostics;
using NGame.Engine;

namespace NGame.Ecs.Worlds;



internal class Chunk(
	int maxSize,
	Array[] componentArrays,
	IReadOnlyDictionary<Type, int> typeIndices
)
{
	private readonly Array[] _componentArrays = componentArrays;
	private readonly IReadOnlyDictionary<Type, int> _typeIndices = typeIndices;
	private readonly Entity[] _keys = new Entity[maxSize];


	public int MaxSize { get; } = maxSize;
	public bool HasSpace => KeyCount < MaxSize;
	public bool HasKeys => KeyCount > 0;

	private int KeyCount { get; set; }


	public Span<Entity> GetKeySpan() => _keys.AsSpan(0, KeyCount);


	public Span<T> GetSpan<T>(int typeIndex)
	{
		var componentArray = (T[])_componentArrays[typeIndex];
		return componentArray.AsSpan(0, KeyCount);
	}


	public bool TryGet<TComponent>(int rowIndex, out TComponent component)
	{
		if (_typeIndices.TryGetValue(typeof(TComponent), out var typeIndex))
		{
			component = ((TComponent[])_componentArrays[typeIndex])[rowIndex];
			return true;
		}

		component = default!;
		return false;
	}


	public Dictionary<Type, object> GetComponents(int rowIndex) =>
		_typeIndices.ToDictionary(
			kvp => kvp.Key,
			kvp =>
			{
				var array = _componentArrays[kvp.Value];
				return array.GetValue(rowIndex) ?? throw new InvalidOperationException();
			}
		);


	public int AddKey(Entity entity, IReadOnlyDictionary<Type, object> components)
	{
		Debug.Assert(KeyCount < MaxSize);

		var rowIndex = KeyCount;
		_keys[rowIndex] = entity;

		foreach (var component in components)
		{
			var typeIndex = _typeIndices[component.Key];
			var array = _componentArrays[typeIndex];
			array.SetValue(component.Value, rowIndex);
		}

		KeyCount++;
		return rowIndex;
	}


	public object GetValue(Type type, int keyIndex)
	{
		var typeIndex = _typeIndices[type];
		return _componentArrays[typeIndex].GetValue(keyIndex) ??
		       throw new InvalidOperationException();
	}


	public int TransferKeyIn(
		Entity entity,
		Chunk source,
		int sourceIndex,
		IReadOnlyDictionary<Type, object>? addedComponents
	)
	{
		Debug.Assert(KeyCount < MaxSize);

		var targetIndex = KeyCount;
		_keys[targetIndex] = entity;

		foreach (var (type, sourceTypeIndex) in source._typeIndices)
		{
			if (_typeIndices.TryGetValue(type, out var targetTypeIndex))
			{
				Array.Copy(
					source._componentArrays[sourceTypeIndex], sourceIndex,
					_componentArrays[targetTypeIndex], targetIndex,
					1);
			}
		}

		if (addedComponents != null)
		{
			foreach (var (type, value) in addedComponents)
			{
				var addedTypeIndex = _typeIndices[type];
				_componentArrays[addedTypeIndex].SetValue(value, targetIndex);
			}
		}

		KeyCount++;
		return targetIndex;
	}


	public void UpdateComponent<TComponent>(int rowIndex, TComponent component)
		where TComponent : notnull
	{
		var typeIndex = _typeIndices[typeof(TComponent)];
		((TComponent[])_componentArrays[typeIndex])[rowIndex] = component;
	}


	public void UpdateComponent(int rowIndex, Type type, object component)
	{
		var typeIndex = _typeIndices[type];
		var componentArray = _componentArrays[typeIndex];
		componentArray.SetValue(component, rowIndex);
	}


	public Entity? RemoveKey(int rowIndex)
	{
		var newKeyCount = KeyCount - 1;

		Entity? swappedEntity = null;

		if (rowIndex != newKeyCount)
		{
			var lastKey = _keys[newKeyCount];
			_keys[rowIndex] = lastKey;
			swappedEntity = lastKey;

			foreach (var componentType in _componentArrays)
			{
				Array.Copy(componentType, newKeyCount, componentType, rowIndex, 1);
			}
		}

		KeyCount = newKeyCount;

		foreach (var componentType in _componentArrays)
		{
			Array.Clear(componentType, KeyCount, 1);
		}

		_keys[KeyCount] = default!;

		return swappedEntity;
	}
}

using System.Diagnostics;
using NGame.Ecs.ChangeBuffers;
using NGame.Engine;

namespace NGame.Ecs.Worlds;



internal class Chunk(
	int maxSize,
	Array[] componentArrays,
	IReadOnlyDictionary<Type, int> typeIndices
)
{
	private readonly Entity[] _keys = new Entity[maxSize];
	private readonly Dictionary<Entity, int> _keyIndices = [];


	public int MaxSize { get; } = maxSize;
	public bool HasSpace => KeyCount < MaxSize;
	public bool HasKeys => KeyCount > 0;

	private int KeyCount { get; set; }


	public Span<Entity> GetKeySpan() => _keys.AsSpan(0, KeyCount);


	public Span<T> GetSpan<T>()
	{
		var typeIndex = typeIndices[typeof(T)];
		var array = componentArrays[typeIndex];
		var componentArray = (T[])array;
		return componentArray.AsSpan(0, KeyCount);
	}


	public ComponentSet GetComponentSet(Entity key)
	{
		var keyIndex = _keyIndices[key];

		var components = typeIndices.ToDictionary(
			kvp => kvp.Key,
			kvp =>
			{
				var array = componentArrays[kvp.Value];
				return array.GetValue(keyIndex) ?? throw new InvalidOperationException();
			}
		);

		return new ComponentSet(components);
	}


	public void AddKey(Entity key, IReadOnlyDictionary<Type, object> componentValues)
	{
		Debug.Assert(KeyCount < MaxSize);

		_keys[KeyCount] = key;
		_keyIndices[key] = KeyCount;

		foreach (var component in componentValues)
		{
			var typeIndex = typeIndices[component.Key];
			var array = componentArrays[typeIndex];
			array.SetValue(component.Value, KeyCount);
		}

		KeyCount++;
	}


	public void UpdateComponent<TComponent>(Entity key, TComponent component)
		where TComponent : notnull
	{
		UpdateComponent(key, typeof(TComponent), component);
	}


	public void UpdateComponent(Entity key, Type type, object component)
	{
		var keyIndex = _keyIndices[key];
		var typeIndex = typeIndices[type];
		var componentArray = componentArrays[typeIndex];
		componentArray.SetValue(component, keyIndex);
	}


	public void RemoveKey(Entity key)
	{
		var index = _keyIndices[key];
		var newKeyCount = KeyCount - 1;

		if (index != newKeyCount)
		{
			MoveKey(newKeyCount, index);
		}

		KeyCount = newKeyCount;

		foreach (var componentType in componentArrays)
		{
			Array.Clear(componentType, KeyCount, 1);
		}

		_keys[KeyCount] = default!;
		_keyIndices.Remove(key);
	}


	private void MoveKey(int fromIndex, int toIndex)
	{
		Debug.Assert(fromIndex >= 0);
		Debug.Assert(fromIndex < KeyCount);
		Debug.Assert(toIndex >= 0);
		Debug.Assert(toIndex < KeyCount);
		Debug.Assert(fromIndex != toIndex);

		var lastKey = _keys[fromIndex];
		_keys[toIndex] = lastKey;

		foreach (var componentType in componentArrays)
		{
			Array.Copy(componentType, fromIndex, componentType, toIndex, 1);
		}

		_keyIndices[lastKey] = toIndex;
	}
}

namespace NGame.Ecs.ChangeBuffers;



internal class ComponentSet(Dictionary<Type, object> components)
{
	public Dictionary<Type, object> Components { get; } = components;


	public void AddComponent(object component)
	{
		Components[component.GetType()] = component;
	}


	public void AddComponents(IEnumerable<object> components)
	{
		foreach (var component in components)
		{
			Components[component.GetType()] = component;
		}
	}


	public bool TryGetComponent<TComponent>(out TComponent component)
	{
		var result = Components.TryGetValue(typeof(TComponent), out var c);
		component = result ? (TComponent)c! : default!;
		return result;
	}
}

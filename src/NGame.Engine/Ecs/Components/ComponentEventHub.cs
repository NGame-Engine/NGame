using NGame.Engine;

namespace NGame.Ecs.Components;



public interface IComponentEventHub
{
	IComponentEventSet<T> For<T>();
}



public interface IComponentEventSet<out T>
{
	event ReactToComponent<T>? Added;
	event ReactToComponent<T>? Removing;
}



public delegate void ReactToComponent<in T>(Entity entity, T component);



internal interface IComponentEventInvoker
{
	void InvokeAdded(Entity entity, Type type, object component);
	void InvokeRemoving(Entity entity, Type type, object component);
}



internal class ComponentEventHub : IComponentEventHub, IComponentEventInvoker
{
	private readonly Dictionary<Type, ComponentEventSet> _componentEventSets = [];


	public IComponentEventSet<T> For<T>()
	{
		if (_componentEventSets.TryGetValue(typeof(T), out var eventSet))
		{
			return (ComponentEventSet<T>)eventSet;
		}

		eventSet = new ComponentEventSet<T>();
		_componentEventSets.Add(typeof(T), eventSet);
		return (ComponentEventSet<T>)eventSet;
	}


	public void InvokeAdded(Entity entity, Type type, object component)
	{
		if (!_componentEventSets.TryGetValue(type, out var value)) return;
		value.InvokeAdded(entity, component);
	}


	public void InvokeRemoving(Entity entity, Type type, object component)
	{
		if (!_componentEventSets.TryGetValue(type, out var value)) return;
		value.InvokeRemoving(entity, component);
	}
}

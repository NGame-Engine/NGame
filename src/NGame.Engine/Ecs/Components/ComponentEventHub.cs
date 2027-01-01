namespace NGame.Ecs.Components;



public interface IComponentEventHub
{
	IComponentEventSet<T> For<T>();
	void NotifyAdded(Guid entityId, Type type, object component);
	void NotifyRemoving(Guid entityId, Type type, object component);
	void FlushEvents();
}



internal class ComponentEventHub : IComponentEventHub
{
	private readonly Dictionary<Type, ComponentEventSet> _eventSets = [];
	private readonly List<ComponentEvent> _addEvents = [];
	private readonly List<ComponentEvent> _removeEvents = [];


	public IComponentEventSet<T> For<T>()
	{
		if (_eventSets.TryGetValue(typeof(T), out var eventSet))
		{
			return (ComponentEventSet<T>)eventSet;
		}

		eventSet = new ComponentEventSet<T>();
		_eventSets.Add(typeof(T), eventSet);
		return (ComponentEventSet<T>)eventSet;
	}


	public void NotifyAdded(Guid entityId, Type type, object component)
	{
		_addEvents.Add(new ComponentEvent(entityId, type, component));
	}


	public void NotifyRemoving(Guid entityId, Type type, object component)
	{
		_removeEvents.Add(new ComponentEvent(entityId, type, component));
	}


	public void FlushEvents()
	{
		var addEvents = _addEvents.ToList();
		_addEvents.Clear();
		foreach (var componentEvent in addEvents)
		{
			if (!_eventSets.TryGetValue(componentEvent.Type, out var eventSet)) continue;
			eventSet.InvokeAdded(componentEvent.EntityId, componentEvent.Component);
		}

		var removeEvents = _removeEvents.ToList();
		_removeEvents.Clear();
		foreach (var componentEvent in removeEvents)
		{
			if (!_eventSets.TryGetValue(componentEvent.Type, out var eventSet)) continue;
			eventSet.InvokeRemoving(componentEvent.EntityId, componentEvent.Component);
		}
	}



	private readonly struct ComponentEvent(Guid entityId, Type type, object component)
	{
		public readonly Guid EntityId = entityId;
		public readonly Type Type = type;
		public readonly object Component = component;
	}
}

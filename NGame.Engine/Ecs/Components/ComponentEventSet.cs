using NGame.Engine;

namespace NGame.Ecs.Components;



public interface IComponentEventSet<T>
{
	public delegate void ReactToComponent(Entity entity, T component);

	event ReactToComponent? Added;
	event ReactToComponent? Removing;
}



internal abstract class ComponentEventSet
{
	public abstract void InvokeAdded(Entity entity, object component);
	public abstract void InvokeRemoving(Entity entity, object component);
}



internal class ComponentEventSet<T> : ComponentEventSet, IComponentEventSet<T>
{
	public event IComponentEventSet<T>.ReactToComponent? Added;
	public event IComponentEventSet<T>.ReactToComponent? Removing;


	public override void InvokeAdded(Entity entity, object component)
	{
		Added?.Invoke(entity, (T)component);
	}


	public override void InvokeRemoving(Entity entity, object component)
	{
		Removing?.Invoke(entity, (T)component);
	}
}

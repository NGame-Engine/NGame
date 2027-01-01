namespace NGame.Ecs.Components;



public interface IComponentEventSet<T>
{
	public delegate void ReactToComponent(Guid entityId, T component);

	event ReactToComponent? Added;
	event ReactToComponent? Removing;
}



internal abstract class ComponentEventSet
{
	public abstract void InvokeAdded(Guid entityId, object component);
	public abstract void InvokeRemoving(Guid entityId, object component);
}



internal class ComponentEventSet<T> : ComponentEventSet, IComponentEventSet<T>
{
	public event IComponentEventSet<T>.ReactToComponent? Added;
	public event IComponentEventSet<T>.ReactToComponent? Removing;


	public override void InvokeAdded(Guid entityId, object component)
	{
		Added?.Invoke(entityId, (T)component);
	}


	public override void InvokeRemoving(Guid entityId, object component)
	{
		Removing?.Invoke(entityId, (T)component);
	}
}

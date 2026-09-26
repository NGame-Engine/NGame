using NGame.Engine;

namespace NGame.Ecs.Components;



internal abstract class ComponentEventSet
{
	public abstract void InvokeAdded(Entity entity, object component);
	public abstract void InvokeRemoving(Entity entity, object component);
}



internal class ComponentEventSet<T> : ComponentEventSet, IComponentEventSet<T>
{
	public event ReactToComponent<T>? Added;
	public event ReactToComponent<T>? Removing;


	public override void InvokeAdded(Entity entity, object component)
	{
		Added?.Invoke(entity, (T)component);
	}


	public override void InvokeRemoving(Entity entity, object component)
	{
		Removing?.Invoke(entity, (T)component);
	}
}

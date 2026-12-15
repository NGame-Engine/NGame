#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public interface IComponentWrapper<TComponent> where TComponent : struct
{
	Entity Entity { get; }
	TComponent Get();
	void Edit(ActionRef<TComponent> update);
}



internal class ComponentWrapper<TComponent>(IEcs ecs, Entity entity)
	: IComponentWrapper<TComponent> where TComponent : struct
{
	public Entity Entity { get; } = entity;
	public TComponent Get() => ecs.GetComponent<TComponent>(Entity);
	public void Edit(ActionRef<TComponent> update) => ecs.EditComponent(Entity, update);
}

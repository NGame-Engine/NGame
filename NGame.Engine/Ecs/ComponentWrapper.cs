using NGame.Engine;

namespace NGame.Ecs;



internal class ComponentWrapper<TComponent>(IEcs ecs, Entity entity)
	: IComponentWrapper<TComponent> where TComponent : struct
{
	public Entity Entity { get; } = entity;
	public TComponent Get() => ecs.GetComponent<TComponent>(Entity);
	public void Edit(ActionRef<TComponent> update) => ecs.EditComponent(Entity, update);
}

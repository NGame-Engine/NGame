using NGame.Engine;

namespace NGame.Ecs;



internal class ComponentWrapper<TComponent>(IEcs ecs, Guid entityId)
	: IComponentWrapper<TComponent> where TComponent : struct
{
	public Guid EntityId { get; } = entityId;
	public TComponent Get() => ecs.GetComponent<TComponent>(EntityId);
	public void Edit(ActionRef<TComponent> update) => ecs.EditComponent(EntityId, update);
}

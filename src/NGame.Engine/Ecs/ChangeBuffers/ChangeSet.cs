using NGame.Engine;

namespace NGame.Ecs.ChangeBuffers;



internal class ChangeSet(Entity entity, ComponentSet componentsToAdd)
{
	public Entity Entity { get; } = entity;
	public bool CreateEntity { get; set; }
	public ComponentSet ComponentsToAdd { get; } = componentsToAdd;
	public List<(Type, object)> ComponentsToUpdate { get; } = [];
	public List<Type> ComponentsToDestroy { get; } = [];
	public bool DestroyEntity { get; set; }


	public static ChangeSet Create(Entity entity) =>
		new(entity, new ComponentSet([]));
}

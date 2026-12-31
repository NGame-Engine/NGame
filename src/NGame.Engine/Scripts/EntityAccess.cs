using NGame.Ecs;
using NGame.Engine;

namespace NGame.Scripts;



internal class EntityAccess(EntityAccessor entityAccessor, IEcs ecs) : IEntityAccess
{
	public IEntityBuilder Add(string name = "Entity") => ecs.AddEntity(name);
	public void Destroy(Guid entityId) => ecs.DestroyEntity(entityId);
	public void DestroySelf() => Destroy(entityAccessor.EntityId);
}

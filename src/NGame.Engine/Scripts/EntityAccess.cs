using NGame.Ecs;
using NGame.Engine;

namespace NGame.Scripts;



internal class EntityAccess(Entity internalEntity, IEcs ecs) : IEntityAccess
{
	public IEntityBuilder Add(string name = "Entity") => ecs.AddEntity(name);
	public void Destroy(Entity entity) => ecs.DestroyEntity(entity);
	public void DestroySelf() => Destroy(internalEntity);
}

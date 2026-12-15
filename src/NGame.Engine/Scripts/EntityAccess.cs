using NGame.Ecs;
using NGame.Engine;

namespace NGame.Scripts;




internal class EntityAccess(EntityAccessor entityAccessor, IEcs ecs) : IEntityAccess
{
	private readonly Entity _internalEntity = entityAccessor.GetRequiredEntity();
	public IEntityBuilder Add(string name = "Entity") => ecs.AddEntity(name);
	public void Destroy(Entity entity) => ecs.DestroyEntity(entity);
	public void DestroySelf() => Destroy(_internalEntity);
}

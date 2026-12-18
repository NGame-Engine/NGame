using NGame.Ecs;

namespace NGame.Engine;



public interface IEntityAccess
{
	IEntityBuilder Add(string name = "Entity");
	void Destroy(Guid entityId);
	void DestroySelf();
}

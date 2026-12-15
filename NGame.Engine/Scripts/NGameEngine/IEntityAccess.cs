using NGame.Ecs;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public interface IEntityAccess
{
	IEntityBuilder Add(string name = "Entity");
	void Destroy(Entity entity);
	void DestroySelf();
}

using NGame.Engine;

namespace NGame.Ecs;



public interface IComponentChangeListener<in TComponent>
{
	void Add(Entity entity, TComponent component);
	void Remove(Entity entity, TComponent component);
}

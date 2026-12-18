namespace NGame.Ecs;



public interface IComponentChangeListener<in TComponent>
{
	void Add(Guid entityId, TComponent component);
	void Remove(Guid entityId, TComponent component);
}

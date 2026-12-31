namespace NGame.Engine;



public interface IComponentWrapper<TComponent> where TComponent : struct
{
	Guid EntityId { get; }
	TComponent Get();
	void Edit(ActionRef<TComponent> update);
}

namespace NGame.Engine;



public interface IComponentWrapper<TComponent> where TComponent : struct
{
	Entity Entity { get; }
	TComponent Get();
	void Edit(ActionRef<TComponent> update);
}

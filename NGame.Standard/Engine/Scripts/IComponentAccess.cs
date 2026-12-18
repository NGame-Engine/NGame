using NGame.Engine;

namespace NGame.Scripts.NGameEngine;



public interface IComponentAccess
{
	void Add<TComponent>(TComponent component)
		where TComponent : notnull;


	void Add<TComponent>(TComponent component, Guid entityId)
		where TComponent : notnull;


	void Edit<TComponent>(ActionRef<TComponent> update)
		where TComponent : struct;


	T Get<T>(Guid entityId) where T : notnull;
	T Get<T>() where T : notnull;
	T? GetOptional<T>(Guid entityId) where T : notnull;
	T? GetOptional<T>() where T : notnull;


	void UpdateExisting<TComponent>(TComponent component, Guid entityId)
		where TComponent : notnull;


	void UpdateExisting<TComponent>(TComponent component)
		where TComponent : notnull;


	IComponentWrapper<TComponent> GetWrapped<TComponent>()
		where TComponent : struct;
}

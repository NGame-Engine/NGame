using NGame.Ecs;
using NGame.Engine;
using NGame.Scripts.NGameEngine;

namespace NGame.Scripts;




internal class ComponentAccess(Entity internalEntity, IEcs ecs) : IComponentAccess
{
	public void Add<TComponent>(TComponent component)
		where TComponent : notnull =>
		ecs.AddNewComponent(internalEntity, component);


	public void Add<TComponent>(TComponent component, Entity entity)
		where TComponent : notnull =>
		ecs.AddNewComponent(entity, component);


	public void Edit<TComponent>(ActionRef<TComponent> update)
		where TComponent : struct =>
		ecs.EditComponent(internalEntity, update);


	public T Get<T>(Entity entity) where T : notnull =>
		ecs.GetOptionalComponent<T>(entity) ??
		throw new InvalidOperationException();


	public T Get<T>() where T : notnull =>
		Get<T>(internalEntity);


	public T? GetOptional<T>(Entity entity) where T : notnull =>
		ecs.GetOptionalComponent<T>(entity);


	public T? GetOptional<T>() where T : notnull =>
		GetOptional<T>(internalEntity);


	public void UpdateExisting<TComponent>(TComponent component, Entity entity)
		where TComponent : notnull =>
		ecs.UpdateExistingComponent(entity, component);


	public void UpdateExisting<TComponent>(TComponent component)
		where TComponent : notnull =>
		ecs.UpdateExistingComponent(internalEntity, component);


	public IComponentWrapper<TComponent> GetWrapped<TComponent>()
		where TComponent : struct =>
		new ComponentWrapper<TComponent>(ecs, internalEntity);
}

using NGame.Ecs;
using NGame.Engine;
using NGame.Scripts.NGameEngine;

namespace NGame.Scripts;




internal class ComponentAccess(EntityAccessor entityAccessor, IEcs ecs) : IComponentAccess
{
	public void Add<TComponent>(TComponent component)
		where TComponent : notnull =>
		ecs.AddNewComponent(entityAccessor.EntityId, component);


	public void Add<TComponent>(TComponent component, Guid entityId)
		where TComponent : notnull =>
		ecs.AddNewComponent(entityId, component);


	public void Edit<TComponent>(ActionRef<TComponent> update)
		where TComponent : struct =>
		ecs.EditComponent(entityAccessor.EntityId, update);


	public T Get<T>(Guid entityId) where T : notnull =>
		ecs.GetOptionalComponent<T>(entityId) ??
		throw new InvalidOperationException();


	public T Get<T>() where T : notnull =>
		Get<T>(entityAccessor.EntityId);


	public T? GetOptional<T>(Guid entityId) where T : notnull =>
		ecs.GetOptionalComponent<T>(entityId);


	public T? GetOptional<T>() where T : notnull =>
		GetOptional<T>(entityAccessor.EntityId);


	public void UpdateExisting<TComponent>(TComponent component, Guid entityId)
		where TComponent : notnull =>
		ecs.UpdateExistingComponent(entityId, component);


	public void UpdateExisting<TComponent>(TComponent component)
		where TComponent : notnull =>
		ecs.UpdateExistingComponent(entityAccessor.EntityId, component);


	public IComponentWrapper<TComponent> GetWrapped<TComponent>()
		where TComponent : struct =>
		new ComponentWrapper<TComponent>(ecs, entityAccessor.EntityId);
}

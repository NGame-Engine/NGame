using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using NGame.Ecs;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public abstract class Script
{
	[JsonIgnore] public ScriptPlugin Plugin { get; internal set; } = null!;
	[JsonIgnore] public Entity Entity => Plugin.Entity;
	[JsonIgnore] public IStaticInputListener Input => Plugin.Input;

	// TODO causes warnings "Evaluation of this argument may be expensive and unnecessary if logging is disabled"
	[JsonIgnore] public ILogger Log => Plugin.Logger;


	public virtual void OnUpdate() { }
	public virtual void OnEnable() { }
	public virtual void OnDisable() { }

	public Time GetTime() => Plugin.Time;


	#region Entities

	public IEntityBuilder AddEntity(string name = "Entity") =>
		Plugin.Ecs.AddEntity(name);


	public void DestroyEntity(Entity entity) =>
		Plugin.Ecs.DestroyEntity(entity);


	public void DestroyEntity() => DestroyEntity(Entity);

	#endregion


	#region Components

	public void AddComponent<TComponent>(TComponent component)
		where TComponent : notnull =>
		Plugin.Ecs.AddNewComponent(Entity, component);


	public void AddComponent<TComponent>(TComponent component, Entity entity)
		where TComponent : notnull =>
		Plugin.Ecs.AddNewComponent(entity, component);


	public void EditComponent<TComponent>(ActionRef<TComponent> update)
		where TComponent : struct =>
		Plugin.Ecs.EditComponent(Entity, update);


	public T GetComponent<T>(Entity entity) where T : notnull =>
		Plugin.Ecs.GetOptionalComponent<T>(entity) ??
		throw new InvalidOperationException();


	public T GetComponent<T>() where T : notnull =>
		GetComponent<T>(Entity);


	public T? GetOptionalComponent<T>(Entity entity) where T : notnull =>
		Plugin.Ecs.GetOptionalComponent<T>(entity);


	public T? GetOptionalComponent<T>() where T : notnull =>
		GetOptionalComponent<T>(Entity);


	public void UpdateExistingComponent<TComponent>(TComponent component, Entity entity)
		where TComponent : notnull =>
		Plugin.Ecs.UpdateExistingComponent(entity, component);


	public void UpdateExistingComponent<TComponent>(TComponent component)
		where TComponent : notnull =>
		Plugin.Ecs.UpdateExistingComponent(Entity, component);

	#endregion


	#region ComponentWrappers

	public ComponentWrapper<TComponent> GetComponentWrapper<TComponent>()
		where TComponent : struct =>
		Plugin.GetComponentWrapper<TComponent>();


	public ComponentWrapper<Transform> GetTransform() =>
		Plugin.GetTransform();

	#endregion
}

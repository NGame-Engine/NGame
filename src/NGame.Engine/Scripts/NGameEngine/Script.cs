using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using NGame.Ecs;
using NGame.Parallelism;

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


	#region Async

	public void StartAsync(Func<Task> operation) =>
		_ = Plugin.Logger.RunAsyncWithErrorLogging(operation);

	public void StartAsync<TProgress>(Func<IProgress<TProgress>, Task> operation, IProgress<TProgress> progress) =>
		StartAsync(() => operation(progress));

	public void StartAsync<TProgress>(Func<IProgress<TProgress>, Task> operation, Action<TProgress> onProgress) =>
		StartAsync(operation, new Progress<TProgress>(onProgress));


	public FrameAwaitable WaitNextFrame() =>
		Plugin.AsyncScheduler.WaitNextFrame();


	public SimulatedTimeAwaitable WaitSimulated(TimeSpan duration) =>
		Plugin.AsyncScheduler.WaitSimulated(duration);


	public RealtimeAwaitable WaitRealtime(TimeSpan duration) =>
		Plugin.AsyncScheduler.WaitRealtime(duration);


	public ThreadAwaitable<T> RunOnThread<T>(Func<T> work) =>
		Plugin.AsyncScheduler.RunOnThread(work);


	public ThreadAwaitable<T> RunOnThread<T>(
		Func<CancellationToken, T> work,
		CancellationToken cancellationToken = default
	) => Plugin.AsyncScheduler.RunOnThread(work, cancellationToken);


	public ThreadAwaitable<T> RunOnThread<T>(Func<Task<T>> work) =>
		Plugin.AsyncScheduler.RunOnThread(work);


	public ThreadAwaitable<T> RunOnThread<T>(
		Func<CancellationToken, Task<T>> work,
		CancellationToken cancellationToken = default
	) => Plugin.AsyncScheduler.RunOnThread(work, cancellationToken);


	public ThreadAwaitable RunOnThread(Func<Task> work) =>
		Plugin.AsyncScheduler.RunOnThread(work);


	public ThreadAwaitable RunOnThread(
		Func<CancellationToken, Task> work,
		CancellationToken cancellationToken = default
	) => Plugin.AsyncScheduler.RunOnThread(work, cancellationToken);

	#endregion
}

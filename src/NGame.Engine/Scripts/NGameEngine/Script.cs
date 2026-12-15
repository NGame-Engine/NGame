using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using NGame.Parallelism;
using NGame.Scripts.NGameEngine;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public abstract class Script
{
	[JsonIgnore] public IScriptPlugin Plugin { get; internal set; } = null!;
	[JsonIgnore] public Entity Entity => Plugin.Entity;
	[JsonIgnore] public IStaticInputListener Input => Plugin.Input;

	// TODO causes warnings "Evaluation of this argument may be expensive and unnecessary if logging is disabled"
	[JsonIgnore] public ILogger Log => Plugin.Logger;
	[JsonIgnore] public Time Time => Plugin.Time;
	[JsonIgnore] public IAsyncScheduler Async => Plugin.AsyncScheduler;
	[JsonIgnore] public IComponentAccess Components => Plugin.ComponentAccess;
	[JsonIgnore] public IEntityAccess Entities => Plugin.EntityAccess;
	[JsonIgnore] public IEcs Ecs => Plugin.Ecs;


	public virtual void OnUpdate() { }
	public virtual void OnEnable() { }
	public virtual void OnDisable() { }


	public void StartAsync(Func<Task> operation) =>
		_ = Plugin.Logger.RunAsyncWithErrorLogging(operation);


	public void StartAsync<TProgress>(
		Func<IProgress<TProgress>, Task> operation,
		IProgress<TProgress> progress
	) =>
		StartAsync(() => operation(progress));


	public void StartAsync<TProgress>(
		Func<IProgress<TProgress>, Task> operation,
		Action<TProgress> onProgress
	) =>
		StartAsync(operation, new Progress<TProgress>(onProgress));
}

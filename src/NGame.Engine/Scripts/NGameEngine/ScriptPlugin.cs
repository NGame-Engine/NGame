using Microsoft.Extensions.Logging;
using NGame.Parallelism;
using NGame.Scripts;
using NGame.Scripts.NGameEngine;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public interface IScriptPlugin
{
	Entity Entity { get; }
	IServiceProvider Services { get; }
	Time Time { get; }
	IEcs Ecs { get; }
	IStaticInputListener Input { get; }
	ILogger Logger { get; }
	IAsyncScheduler AsyncScheduler { get; }
	IEntityAccess EntityAccess { get; }
	IComponentAccess ComponentAccess { get; }
}



internal class ScriptPlugin(
	EntityAccessor entityAccessor,
	IServiceProvider serviceProvider,
	Time time,
	IEcs ecs,
	IStaticInputListener input,
	ILogger<Script> logger,
	IAsyncScheduler asyncScheduler,
	IEntityAccess entityAccess,
	IComponentAccess componentAccess
) : IScriptPlugin
{
	public Entity Entity { get; } = entityAccessor.GetRequiredEntity();
	public IServiceProvider Services { get; } = serviceProvider;
	public Time Time { get; } = time;
	public IEcs Ecs { get; } = ecs;
	public IStaticInputListener Input { get; } = input;
	public ILogger Logger { get; } = logger;
	public IAsyncScheduler AsyncScheduler { get; } = asyncScheduler;
	public IEntityAccess EntityAccess { get; } = entityAccess;
	public IComponentAccess ComponentAccess { get; } = componentAccess;
}

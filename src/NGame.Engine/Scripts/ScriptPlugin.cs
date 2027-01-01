using Microsoft.Extensions.Logging;
using NGame.Engine;
using NGame.Scripts.NGameEngine;

namespace NGame.Scripts;



internal class ScriptPlugin(
	Entity entity,
	IServiceProvider serviceProvider,
	Time time,
	IEcs ecs,
	IInput input,
	ILogger<Script> logger,
	IAsyncScheduler asyncScheduler,
	IEntityAccess entityAccess,
	IComponentAccess componentAccess
) : IScriptPlugin
{
	public Entity Entity { get; } = entity;
	public IServiceProvider Services { get; } = serviceProvider;
	public Time Time { get; } = time;
	public IEcs Ecs { get; } = ecs;
	public IInput Input { get; } = input;
	public ILogger Logger { get; } = logger;
	public IAsyncScheduler AsyncScheduler { get; } = asyncScheduler;
	public IEntityAccess EntityAccess { get; } = entityAccess;
	public IComponentAccess ComponentAccess { get; } = componentAccess;


	public void StartAsync(Func<Task> operation) =>
		_ = RunAsyncWithErrorLogging(operation);


	private async Task RunAsyncWithErrorLogging(Func<Task> operation)
	{
		try
		{
			await operation();
		}
		catch (Exception exception)
		{
			Logger.LogError(exception, "Async operation failed");
		}
	}
}

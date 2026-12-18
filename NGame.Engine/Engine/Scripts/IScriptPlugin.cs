using Microsoft.Extensions.Logging;
using NGame.Scripts.NGameEngine;

namespace NGame.Engine;



public interface IScriptPlugin
{
	Entity Entity { get; }
	IServiceProvider Services { get; }
	Time Time { get; }
	IEcs Ecs { get; }
	IInput Input { get; }
	ILogger Logger { get; }
	IAsyncScheduler AsyncScheduler { get; }
	IEntityAccess EntityAccess { get; }
	IComponentAccess ComponentAccess { get; }

	void StartAsync(Func<Task> operation);
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.UpdateLoop;

namespace NGame.Engine;



public static class UpdateableInstallExtensions
{
	extension(IHost app)
	{
		public IHost UseUpdateable<TUpdateable>()
			where TUpdateable : class, IUpdateable

		{
			var updateable = app.Services.GetRequiredService<TUpdateable>();
			var updateTimer = app.Services.GetRequiredService<IUpdateTimer>();
			updateTimer.Add(updateable);

			return app;
		}
	}
}



public class UpdateLoopOptions
{
	public TimeSpan? FixedTimeStep { get; init; }
	public bool ForceOneUpdatePerDraw { get; init; }
	public int MaxUpdatesPerCall { get; init; } = 5;
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.UpdateLoop;
using UpdateableLogger = NGame.UpdateLoop.UpdateableLogger;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class UpdateLoopInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		// ReSharper disable once UnusedMethodReturnValue.Global
		public IHostApplicationBuilder AddUpdateLoop()
		{
			builder.Services.Configure<UpdateLoopOptions>(_ => { });

			builder.Services.AddSingleton<Time>();

			builder.Services.AddSingleton<IUpdateTimer, UpdateTimer>();
			builder.Services.AddSingleton<UpdateableLogger>();
			builder.Services.AddFactory<TickTimeCalculator, TickTimeCalculatorFactory>();
			builder.Services.AddSingleton(TimeProvider.System);

			return builder;
		}
	}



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

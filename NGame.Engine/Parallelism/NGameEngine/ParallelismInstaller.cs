using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NGame.Parallelism;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class ParallelismInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddParallelism()
		{
			builder.Services.AddSingleton<UpdateLoopSynchronizationContext>();
			builder.Services.AddSingleton<IContinuationQueue, ContinuationQueue>();
			builder.Services.AddSingleton<AsyncScheduler>();
			builder.Services.AddSingleton<IAsyncScheduler>(services =>
				services.GetRequiredService<AsyncScheduler>());
			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseParallelism()
		{
			var context = app.Services.GetRequiredService<UpdateLoopSynchronizationContext>();
			SynchronizationContext.SetSynchronizationContext(context);

			app.UseUpdateable<AsyncScheduler>();

			return app;
		}
	}



	extension(ILogger logger)
	{
		public async Task RunAsyncWithErrorLogging(Func<Task> operation)
		{
			try
			{
				await operation();
			}
			catch (Exception exception)
			{
				logger.LogError(exception, "Async operation failed");
			}
		}
	}
}

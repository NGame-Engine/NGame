using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;

namespace NGame.Parallelism;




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
			var context =
				app.Services.GetRequiredService<UpdateLoopSynchronizationContext>();
			SynchronizationContext.SetSynchronizationContext(context);

			app.UseUpdateable<AsyncScheduler>();

			return app;
		}
	}
}

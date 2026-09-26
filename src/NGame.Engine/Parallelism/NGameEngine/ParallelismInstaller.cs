using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Parallelism;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class ParallelismInstaller
{
	// ReSharper disable once UnusedMethodReturnValue.Global
	public static IHostApplicationBuilder AddParallelism(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<OperationRequestScheduler>();
		builder.Services.AddSingleton<IOperationRequestScheduler>(
			services => services.GetRequiredService<OperationRequestScheduler>());

		builder.Services.AddSingleton<CoroutineUpdater>();

		return builder;
	}


	public static IHost UseParallelism(this IHost app) =>
		app
			.UseUpdateable<CoroutineUpdater>()
			.UseUpdateable<OperationRequestScheduler>();
}

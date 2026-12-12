using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.ApplicationLifecycle;

namespace NGame.Engine;



public static class NGameInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		// TODO Get rid of [RequiresUnreferencedCode]
		[RequiresUnreferencedCode("RequiresUnreferencedCode")]
		public IHostApplicationBuilder AddNGame() =>
			builder
				.AddApplicationLifecycle()
				.AddAssets()
				.AddDefaultComponents()
				.AddEcs()
				.AddInputs()
				.AddParallelism()
				.AddPrefabs()
				.AddScripts()
				.AddUpdateLoop();
	}



	extension(IServiceCollection services)
	{
		public IServiceCollection AddFactory<
			TService,
			[DynamicallyAccessedMembers(
				DynamicallyAccessedMemberTypes.PublicConstructors)]
			TFactory>()
			where TService : class
			where TFactory : class, IFactory<TService>
		{
			services.AddTransient<TFactory>();
			services.AddSingleton(serviceProvider =>
				serviceProvider.GetRequiredService<TFactory>().Create());

			return services;
		}
	}



	extension(IHost app)
	{
		public IHost UseNGame() =>
			app
				.UseAssets()
				.UseEcs()
				// UseDefaultComponents after UseEcs, so that TransformSystem runs after
				// FrameChangeApplier. Otherwise, WorldMatrices are Matrix4x4.Identity
				// for one frame after being spawned.
				.UseDefaultComponents()
				.UseParallelism()
				.UsePrefabs();
	}
}



public interface IFactory<out TService> where TService : class
{
	TService Create();
}

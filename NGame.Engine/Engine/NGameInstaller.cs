using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.ApplicationLifecycle;
using NGame.Assets;
using NGame.DefaultComponents;
using NGame.Ecs;
using NGame.Inputs;
using NGame.Parallelism;
using NGame.Prefabs;
using NGame.Scripts;
using NGame.UpdateLoop;

namespace NGame.Engine;



public static class NGameInstaller
{
	extension(IHostApplicationBuilder builder)
	{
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
				.UseInputs()
				.UseAssets()
				.UseEcs()
				// UseDefaultComponents after UseEcs, so that TransformSystem runs after
				// FrameChangeApplier. Otherwise, WorldMatrices are Matrix4x4.Identity
				// for one frame after being spawned.
				// TODO Find a better way to express order requirement
				.UseDefaultComponents()
				.UseParallelism()
				.UsePrefabs();
	}
}

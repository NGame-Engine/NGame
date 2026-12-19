using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Ecs.ChangeBuffers;
using NGame.Ecs.Components;
using NGame.Ecs.Worlds;
using NGame.Engine;

namespace NGame.Ecs;



public static class EcsInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddEcs()
		{
			builder.Services.AddSingleton<IEcs, EcsImplementation>();

			builder.Services.AddSingleton<World>();
			builder.Services.AddSingleton<ComponentTypeRegistry>();
			builder.Services.AddSingleton<ITypeSetComparer, TypeSetComparer>();
			builder.Services.AddSingleton<ITypeFullNameComparer, TypeFullNameComparer>();

			builder.Services.AddSingleton<ChangeBuffer>();
			builder.Services.AddSingleton<EntityNameRegistry>();
			builder.Services.AddSingleton<QueryExecutor>();
			builder.Services.AddSingleton<IComponentEventHub, ComponentEventHub>();
			builder.Services.AddSingleton<FrameChangeApplier>();

			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseEcs()
		{
			app.UseUpdateable<FrameChangeApplier>();
			return app;
		}
	}
}

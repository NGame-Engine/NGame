using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Ecs;
using NGame.Ecs.ChangeBuffers;
using NGame.Ecs.Components;
using NGame.Ecs.Worlds;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class EcsInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddEcs()
		{
			builder.Services.AddSingleton<IEcs, EcsImplementation>();
			
			builder.Services.AddSingleton<World>();
			builder.Services.AddSingleton<ITypeSetComparer, TypeSetComparer>();
			builder.Services.AddSingleton<ITypeFullNameComparer, TypeFullNameComparer>();
				
			builder.Services.AddSingleton<ChangeBuffer>();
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


		public IHost UseComponentListener<TListener, TComponent>()
			where TListener : IComponentChangeListener<TComponent>
		{
			var componentEventHub = app.Services.GetRequiredService<IComponentEventHub>();
			var listener = app.Services.GetRequiredService<TListener>();

			componentEventHub.For<TComponent>().Added += listener.Add;
			componentEventHub.For<TComponent>().Removing += listener.Remove;

			return app;
		}


		public IHost UseSystem<TSystem, TComponent>()
			where TSystem : class, ISystem<TComponent> =>
			app
				.UseComponentListener<TSystem, TComponent>()
				.UseUpdateable<TSystem>();
	}
}

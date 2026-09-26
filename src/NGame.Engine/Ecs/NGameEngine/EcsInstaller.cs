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
		// ReSharper disable once UnusedMethodReturnValue.Global
		public IHostApplicationBuilder AddEcs()
		{
			builder.Services.AddSingleton<EcsImplementation>();
			builder.Services.AddSingleton<IEcs>(services =>
				services.GetRequiredService<EcsImplementation>());
			builder.Services.AddSingleton<World>();
			builder.Services.AddSingleton<ChangeBuffer>();
			builder.Services.AddSingleton<QueryExecutor>();

			builder.Services.AddSingleton<ComponentEventHub>();
			builder.Services.AddSingleton<IComponentEventHub>(s =>
				s.GetRequiredService<ComponentEventHub>());
			builder.Services.AddSingleton<IComponentEventInvoker>(s =>
				s.GetRequiredService<ComponentEventHub>());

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

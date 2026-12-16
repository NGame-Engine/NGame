using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Ecs;
using NGame.Ecs.Components;

namespace NGame.Engine;



public static class EcsInstallExtensions
{
	extension(IHost app)
	{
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

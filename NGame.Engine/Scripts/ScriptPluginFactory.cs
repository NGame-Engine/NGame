using Microsoft.Extensions.DependencyInjection;
using NGame.Engine;

namespace NGame.Scripts;



internal class ScriptPluginFactory(IServiceProvider serviceProvider)
{
	public ScriptPlugin Create(Entity entity)
	{
		using var scope = serviceProvider.CreateScope();
		var services = scope.ServiceProvider;

		var entityAccess = services.GetRequiredService<EntityAccessor>();
		entityAccess.Entity = entity;
		return services.GetRequiredService<ScriptPlugin>();
	}
}

using Microsoft.Extensions.DependencyInjection;
using NGame.Ecs;

namespace NGame.Scripts;



internal class ScriptPluginFactory(
	IServiceProvider serviceProvider,
	EntityNameRegistry entityNameRegistry
)
{
	public ScriptPlugin Create(Guid entityId)
	{
		using var scope = serviceProvider.CreateScope();
		var services = scope.ServiceProvider;

		var entityAccess = services.GetRequiredService<EntityAccessor>();
		entityAccess.EntityId = entityId;
		entityAccess.EntityName = entityNameRegistry.GetName(entityId) ?? "Entity";
		return services.GetRequiredService<ScriptPlugin>();
	}
}

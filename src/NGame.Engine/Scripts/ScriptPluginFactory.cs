using Microsoft.Extensions.DependencyInjection;
using NGame.Ecs;

namespace NGame.Scripts;



internal class ScriptPluginFactory(
	IServiceProvider serviceProvider,
	EntityNameRegistry entityNameRegistry
) : IDisposable
{
	private readonly Dictionary<ScriptPlugin, IServiceScope> _scopes = [];


	public ScriptPlugin Create(Guid entityId)
	{
		var scope = serviceProvider.CreateScope();

		try
		{
			var services = scope.ServiceProvider;

			var entityAccess = services.GetRequiredService<EntityAccessor>();
			entityAccess.EntityId = entityId;
			entityAccess.EntityName = entityNameRegistry.GetName(entityId) ?? "Entity";

			var scriptPlugin = services.GetRequiredService<ScriptPlugin>();
			_scopes.Add(scriptPlugin, scope);
			return scriptPlugin;
		}
		catch
		{
			scope.Dispose();
			throw;
		}
	}


	public void Release(ScriptPlugin scriptPlugin)
	{
		if (!_scopes.Remove(scriptPlugin, out var scope)) return;
		scope.Dispose();
	}


	public void Dispose()
	{
		var scopes = _scopes.Values.ToArray();
		_scopes.Clear();

		foreach (var scope in scopes)
		{
			scope.Dispose();
		}
	}
}

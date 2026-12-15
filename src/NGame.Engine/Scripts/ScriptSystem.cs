using Microsoft.Extensions.DependencyInjection;
using NGame.Ecs;
using NGame.Engine;

namespace NGame.Scripts;



internal class ScriptSystem<TScript>(
	EntityAccessor entityAccessor,
	IServiceProvider serviceProvider,
	IEcs ecs
) : IScriptSystem<TScript>
	where TScript : Script
{
	private readonly RunOnUpdate _runOnUpdate = new();


	public void Add(Entity entity, TScript component)
	{
		entityAccessor.Entity = entity;
		component.Plugin = serviceProvider.GetRequiredService<ScriptPlugin>();
		entityAccessor.Entity = null;

		component.OnEnable();
	}


	public void Remove(Entity entity, TScript component) => component.OnDisable();


	public void Update()
	{
		var runOnUpdate = _runOnUpdate;
		ecs.Execute<RunOnUpdate, TScript>(ref runOnUpdate);
	}



	private class RunOnUpdate : IQuery<TScript>
	{
		public void Execute(Span<Entity> entities, Span<TScript> component2Span)
		{
			for (int i = 0; i < entities.Length; i++)
			{
				component2Span[i].OnUpdate();
			}
		}
	}
}

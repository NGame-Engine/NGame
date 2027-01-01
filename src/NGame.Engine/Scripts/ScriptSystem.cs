using NGame.Ecs;
using NGame.Engine;

namespace NGame.Scripts;



internal class ScriptSystem<TScript>(
	ScriptPluginFactory scriptPluginFactory,
	IEcs ecs
) : IScriptSystem<TScript>
	where TScript : Script
{
	private readonly RunOnUpdate _runOnUpdate = new();


	public void Add(Guid entityId, TScript component)
	{
		component.Plugin = scriptPluginFactory.Create(entityId);

		component.OnEnable();
	}


	public void Remove(Guid entityId, TScript component)
	{
		try
		{
			component.OnDisable();
		}
		finally
		{
			if (component.Plugin is ScriptPlugin scriptPlugin)
			{
				scriptPluginFactory.Release(scriptPlugin);
			}
		}
	}


	public void Update()
	{
		var runOnUpdate = _runOnUpdate;
		ecs.Execute<RunOnUpdate, TScript>(ref runOnUpdate);
	}



	private class RunOnUpdate : IQuery<TScript>
	{
		public void Execute(Span<Guid> entityIds, Span<TScript> component2Span)
		{
			for (int i = 0; i < entityIds.Length; i++)
			{
				component2Span[i].OnUpdate();
			}
		}
	}
}

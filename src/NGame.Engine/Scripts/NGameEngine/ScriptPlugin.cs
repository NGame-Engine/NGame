using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NGame.Parallelism;
using NGame.Prefabs;
using NGame.Prefabs.StartupScenes;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public class ScriptPlugin(
	Entity entity,
	IServiceProvider serviceProvider,
	Time time,
	IEcs ecs,
	IStaticInputListener input,
	ILogger<Script> logger
)
{
	public Entity Entity { get; } = entity;
	public IServiceProvider Services { get; } = serviceProvider;
	public Time Time { get; } = time;
	public IEcs Ecs { get; } = ecs;
	public IStaticInputListener Input { get; } = input;
	public ILogger Logger { get; } = logger;


	public ComponentWrapper<TComponent> GetComponentWrapper<TComponent>()
		where TComponent : struct =>
		Ecs.GetComponentWrapper<TComponent>(Entity);


	public IPrefabLoader GetSceneLoader() =>
		Services.GetRequiredService<IPrefabLoader>();


	public ComponentWrapper<Transform> GetTransform() =>
		GetComponentWrapper<Transform>();


	public Entity Instantiate(Prefab prefab) =>
		Services
			.GetRequiredService<IPrefabLoader>()
			.Instantiate(prefab);


	public void StartCoroutine(IEnumerator<Wait> coroutine) =>
		Services
			.GetRequiredService<CoroutineUpdater>()
			.StartCoroutine(coroutine);
}

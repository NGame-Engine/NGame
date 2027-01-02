using Microsoft.Extensions.Options;
using NGame.Ecs.ChangeBuffers;
using NGame.Engine;
using NGame.Prefabs.Serializers;

namespace NGame.Prefabs.StartupScenes;



internal class PrefabLoader(
	IOptions<SceneAssetsConfiguration> sceneAssetOptions,
	ChangeBuffer changeBuffer,
	IPrefabInstantiator prefabInstantiator
) : IPrefabLoader
{
	public Task<Prefab> LoadAsync(Guid id, CancellationToken ct = default) =>
		prefabInstantiator.LoadAsync(id, ct);


	public Guid Instantiate(Prefab prefab) =>
		prefabInstantiator.Instantiate(prefab);


	public void LoadStartSceneFromConfiguration()
	{
		var startSceneId = GetStartSceneId();

		// Runs before the update loop, so the update-loop SynchronizationContext
		// has nothing that drains it yet. Task.Run gives the load a thread whose
		// context is null, so its continuations never depend on AsyncScheduler.Update.
		var prefab = Task
			.Run(() => prefabInstantiator.LoadAsync(startSceneId))
			.GetAwaiter()
			.GetResult();

		prefabInstantiator.Instantiate(prefab);
		changeBuffer.ApplyChanges();
	}


	public async Task LoadStartSceneFromConfigurationAsync(
		CancellationToken ct = default
	)
	{
		var startSceneId = GetStartSceneId();
		var prefab = await prefabInstantiator.LoadAsync(startSceneId, ct);

		prefabInstantiator.Instantiate(prefab);
		changeBuffer.ApplyChanges();
	}


	private Guid GetStartSceneId()
	{
		var sceneAssetsConfiguration = sceneAssetOptions.Value;
		Validate(sceneAssetsConfiguration);

		return sceneAssetsConfiguration.StartScene;
	}


	private static void Validate(SceneAssetsConfiguration configuration)
	{
		var sceneIds = configuration.Scenes;

		if (sceneIds.Count == 0)
		{
			throw new InvalidOperationException(
				"No scenes are included in the configuration"
			);
		}

		var startSceneId = configuration.StartScene;

		if (startSceneId == Guid.Empty)
		{
			throw new InvalidOperationException(
				"No start scene selected"
			);
		}

		if (!sceneIds.Contains(startSceneId))
		{
			throw new InvalidOperationException(
				$"Start scene {startSceneId} is not included in the scene list"
			);
		}
	}
}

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
	public Entity Instantiate(Prefab prefab) =>
		prefabInstantiator.Instantiate(prefab.Id).GetAwaiter().GetResult();


	public void LoadStartSceneFromConfiguration()
	{
		var sceneAssetsConfiguration = sceneAssetOptions.Value;
		Validate(sceneAssetsConfiguration);

		var startSceneId = sceneAssetsConfiguration.StartScene;
		prefabInstantiator.Instantiate(startSceneId).GetAwaiter().GetResult();
		changeBuffer.ApplyChanges();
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

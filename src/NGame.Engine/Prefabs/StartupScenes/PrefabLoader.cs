using Microsoft.Extensions.Options;
using NGame.Engine;
using NGame.Prefabs.Serializers;

namespace NGame.Prefabs.StartupScenes;



internal class PrefabLoader(
	IOptions<SceneAssetsConfiguration> sceneAssetOptions,
	IEcs ecs,
	IPrefabInstantiator prefabInstantiator
) : IPrefabLoader
{
	public Entity Instantiate(Prefab prefab) => prefabInstantiator.Instantiate(prefab.Id);


	public void LoadStartSceneFromConfiguration()
	{
		var sceneAssetsConfiguration = sceneAssetOptions.Value;
		Validate(sceneAssetsConfiguration);

		var startSceneId = sceneAssetsConfiguration.StartScene;
		prefabInstantiator.Instantiate(startSceneId);
		ecs.ApplyChanges();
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

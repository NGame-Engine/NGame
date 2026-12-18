using NGame.Engine;
using NGameEditor.Backend.Scenes.SceneStates;
using NGameEditor.Bridge.Scenes;

namespace NGameEditor.Backend.Scenes;



public interface ISceneDescriptionMapper
{
	SceneDescription Map(BackendScene backendScene);
	EntityDescription Map(Prefab entity);
	ComponentDescription Map(object component);
}



public class SceneDescriptionMapper : ISceneDescriptionMapper
{
	public SceneDescription Map(BackendScene backendScene) =>
		new(
			backendScene.FilePath == null
				? null
				: backendScene.FilePath.Name,
			backendScene.SceneAsset.Id,
			backendScene
				.SceneAsset
				.Children
				.Select(Map)
				.ToList()
		);


	public EntityDescription Map(Prefab entity) =>
		new(
			entity.Id,
			entity.Name,
			entity
				.Components
				.Select(Map)
				.ToList()
		);


	public ComponentDescription Map(object component)
	{
		var madeUpGuid = Guid.NewGuid();
		throw new NotImplementedException("no access to entity anymore since refactor");

		var componentType = component.GetType();
		if (componentType == typeof(object))
		{
			return new ComponentDescription(
				madeUpGuid,
				"Unrecognized component",
				false
			);
		}

		var componentDescription = new ComponentDescription(
			madeUpGuid,
			ComponentAttribute.GetName(componentType),
			true
		);

		return componentDescription;
	}
}

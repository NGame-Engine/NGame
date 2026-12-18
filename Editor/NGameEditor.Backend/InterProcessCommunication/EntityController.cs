using NGame.Engine;
using NGameEditor.Backend.Scenes;
using NGameEditor.Backend.Scenes.SceneStates;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Scenes;

namespace NGameEditor.Backend.InterProcessCommunication;



public interface IEntityController
{
	Result<EntityDescription> AddEntity(Guid? parentEntityId);
	Result RemoveEntity(Guid entityId);
	Result SetEntityName(Guid entityId, string newName);
}



public class EntityController(
	ISceneState sceneState,
	ISceneDescriptionMapper sceneDescriptionMapper
) : IEntityController
{
	public Result<EntityDescription> AddEntity(Guid? parentEntityId)
	{
		var backendScene = sceneState.LoadedBackendScene;
		var sceneAsset = backendScene.SceneAsset;

		var entityEntry = new Prefab
		{
			Id = Guid.NewGuid(),
			Name = "New Entity"
		};

		var entityDescription = sceneDescriptionMapper.Map(entityEntry);

		if (parentEntityId != null)
		{
			return
				sceneAsset
					.GetEntityById(parentEntityId.Value)
					.Then(() => entityDescription);
		}


		sceneAsset.Children.Add(entityEntry);
		return Result.Success(entityDescription);
	}


	public Result RemoveEntity(Guid entityId)
	{
		var backendScene = sceneState.LoadedBackendScene;
		var sceneAsset = backendScene.SceneAsset;

		var containingCollection =
			sceneAsset
				.Children
				.FindCollectionWithEntity(entityId);

		if (containingCollection == null)
		{
			return Result.Error($"Unable to find entity with Id '{entityId}'");
		}

		var entity = containingCollection.First(x => x.Id == entityId);
		containingCollection.Remove(entity);

		return Result.Success();
	}


	public Result SetEntityName(Guid entityId, string newName) =>
		sceneState
			.LoadedBackendScene
			.SceneAsset
			.GetEntityById(entityId)
			.Then(x => x.Name = newName);
}

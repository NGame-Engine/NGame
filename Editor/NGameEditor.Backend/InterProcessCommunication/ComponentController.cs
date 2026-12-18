using NGameEditor.Backend.Projects;
using NGameEditor.Backend.Scenes;
using NGameEditor.Backend.Scenes.SceneStates;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Scenes;

namespace NGameEditor.Backend.InterProcessCommunication;



public interface IComponentController
{
	Result<ComponentDescription> AddComponent(
		Guid entityId,
		ComponentTypeDefinition componentTypeDefinition
	);
}



public class ComponentController(
	ProjectDefinition projectDefinition,
	ISceneState sceneState,
	ISceneDescriptionMapper sceneDescriptionMapper
) : IComponentController
{
	public Result<ComponentDescription> AddComponent(
		Guid entityId,
		ComponentTypeDefinition componentTypeDefinition
	)
	{
		var entityEntryResult =
			sceneState
				.LoadedBackendScene
				.SceneAsset
				.GetEntityById(entityId);

		if (entityEntryResult.HasError)
		{
			return Result.Error(entityEntryResult.Errors);
		}

		var entityEntry = entityEntryResult.SuccessValue!;


		var componentType =
			projectDefinition
				.ComponentTypes
				.FirstOrDefault(x => x.FullName == componentTypeDefinition.Identifier);

		if (componentType == null)
		{
			return Result.Error($"Unable to find Component Type {componentTypeDefinition.Identifier}");
		}


		var newComponent = Activator.CreateInstance(componentType)!;

		entityEntry.Components.Add(newComponent);


		var componentDescription = sceneDescriptionMapper.Map(newComponent);
		return Result.Success(componentDescription);
	}
}

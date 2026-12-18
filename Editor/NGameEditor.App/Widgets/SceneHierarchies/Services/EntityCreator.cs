using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Bridge;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Results;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



public interface IEntityCreator
{
	Result CreateEntity(EntityState? parentEntity);
}



public class EntityCreator(
	IClientRunner<IBackendApi> clientRunner,
	IEntityStateMapper entityStateMapper,
	SceneState sceneState,
	ILogger<EntityCreator> logger
) : IEntityCreator
{
	public Result CreateEntity(EntityState? parentEntity) =>
		clientRunner
			.GetClientService()
			.Then(x => x.AddEntity(parentEntity?.Id))
			.Then(entityStateMapper.Map)
			.Then(x =>
			{
				sceneState.SceneEntities.Add(x);
			})
			.IfError(logger.Log);
}

using NGame.Editor.App.Widgets.SceneHierarchies.State;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public interface IEntityCreator
{
	void CreateEntity(EntityState? parentEntity);
}



public class EntityCreator(SceneState sceneState) : IEntityCreator
{
	public void CreateEntity(EntityState? parentEntity) =>
		sceneState.Document?.AddEntity(parentEntity?.Entity, "New Entity");
}

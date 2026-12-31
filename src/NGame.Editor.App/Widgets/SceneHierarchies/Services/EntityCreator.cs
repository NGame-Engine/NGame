using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.History;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public interface IEntityCreator
{
	void CreateEntity(EntityState? parentEntity);
}



public class EntityCreator(
	SceneState sceneState,
	IEditorMutations mutations
) : IEntityCreator
{
	public void CreateEntity(EntityState? parentEntity)
	{
		var document = sceneState.Document;
		if (document == null) return;

		mutations.AddEntity(document, parentEntity?.Id, "New Entity");
	}
}

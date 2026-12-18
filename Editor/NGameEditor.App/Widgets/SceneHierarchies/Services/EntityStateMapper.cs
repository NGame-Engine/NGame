using System.Linq;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Bridge.Scenes;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



public interface IEntityStateMapper
{
	EntityState Map(EntityDescription entityDescription);
}



public class EntityStateMapper(
	IComponentStateMapper componentStateMapper
) : IEntityStateMapper
{
	public EntityState Map(EntityDescription entityDescription) =>
		new(
			entityDescription.Id,
			entityDescription.Name,
			entityDescription.Components.Select(componentStateMapper.MapComponent)
		);
}

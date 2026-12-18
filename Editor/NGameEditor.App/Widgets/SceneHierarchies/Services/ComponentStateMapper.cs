using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Bridge.Scenes;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



public interface IComponentStateMapper
{
	ComponentState MapComponent(ComponentDescription componentDescription);
}



public class ComponentStateMapper : IComponentStateMapper
{
	public ComponentState MapComponent(ComponentDescription componentDescription) =>
		new(
			componentDescription.Id,
			componentDescription.Name,
			componentDescription.IsRecognized
		);
}

using System.Collections.Generic;
using System.Linq;
using NGameEditor.App.Projects;
using NGameEditor.App.Widgets.Inspectors.CustomEditorViews;
using NGameEditor.App.Widgets.SceneHierarchies.State;

namespace NGameEditor.App.Widgets.Inspectors.Services;



public interface IInspectorComponentViewModelMapper
{
	IEnumerable<CustomEditorViewModel> Map(EntityState entityState);
}



public class InspectorComponentViewModelMapper(
	IProjectSessionProvider sessionProvider,
	SceneState sceneState,
	IEditorElementMapper editorElementMapper
)
	: IInspectorComponentViewModelMapper
{
	public IEnumerable<CustomEditorViewModel> Map(EntityState entityState)
	{
		var inspector = sessionProvider.Current?.Inspector;
		if (inspector == null) return [];

		return entityState.Components.Select(component =>
		{
			var element = inspector.BuildComponent(
				component.Component,
				() => sceneState.Document?.MarkChanged()
			);

			return editorElementMapper.Map(
				element,
				() => entityState.Entity.RemoveComponent(component.Component)
			);
		});
	}
}

using System.Collections.Generic;
using System.Linq;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.SceneHierarchies.State;

namespace NGame.Editor.App.Widgets.Inspectors.Services;



public interface IInspectorComponentViewModelMapper
{
	IEnumerable<CustomEditorViewModel> Map(EntityState entityState);
}



public class InspectorComponentViewModelMapper(
	ISolutionSessionProvider sessionProvider,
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

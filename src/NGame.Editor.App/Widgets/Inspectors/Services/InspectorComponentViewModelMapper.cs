using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.History;

namespace NGame.Editor.App.Widgets.Inspectors.Services;



public interface IInspectorComponentViewModelMapper
{
	IEnumerable<CustomEditorViewModel> Map(EntityState entityState);
}



public class InspectorComponentViewModelMapper(
	ISolutionSessionProvider sessionProvider,
	SceneState sceneState,
	IEditorElementMapper editorElementMapper,
	IEditorMutations mutations
)
	: IInspectorComponentViewModelMapper
{
	public IEnumerable<CustomEditorViewModel> Map(EntityState entityState)
	{
		var session = sessionProvider.Current;
		var inspector = session?.Inspector;
		var document = sceneState.Document;

		if (inspector == null || document == null) return [];

		return entityState
			.Components.Select((component, index) =>
			{
				var element = inspector.BuildComponent(
					document,
					entityState.Id,
					index,
					component.Component
				);

				return editorElementMapper.Map(
					element,
					() =>
					{
						var currentDocument = sceneState.Document;
						if (currentDocument == null) return;

						var currentIndex = entityState
							.Entity
							.Components
							.Select((current, index) => (current, index))
							.Where(x => ReferenceEquals(
								x.current.Node,
								component.Component.Node
							))
							.Select(x => (int?)x.index)
							.FirstOrDefault();

						if (currentIndex == null) return;

						mutations.RemoveComponent(
							currentDocument,
							entityState.Id,
							currentIndex.Value
						);
					}
				);
			})
			.ToArray();
	}
}

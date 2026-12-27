using System.Windows.Input;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Projects;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Services;



public interface IAddComponentMenuEntryFactory
{
	IEnumerable<MenuEntryViewModel> Create(EntityState entityState);
}



public class AddComponentMenuEntryFactory(
	ISolutionSessionProvider sessionProvider,
	SceneState sceneState,
	IEditorMutations mutations
) : IAddComponentMenuEntryFactory
{
	public IEnumerable<MenuEntryViewModel> Create(EntityState entityState)
	{
		var componentTypes = sessionProvider.Current?.Types.ComponentTypes;
		if (componentTypes == null) return [];

		var roots = new List<MenuNode>();

		foreach (var definition in componentTypes)
		{
			var segments = definition.Discriminator.Split(
				'/',
				StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
			);

			if (segments.Length == 0) segments = [definition.Name];

			var siblings = roots;
			MenuNode? node = null;

			for (var index = 0; index < segments.Length; index++)
			{
				var header = segments.Length == 1
					? definition.Name
					: segments[index];

				node = GetOrAdd(siblings, header);
				siblings = node.Children;
			}

			node!.Command = ReactiveCommand.Create(() =>
			{
				var document = sceneState.Document;
				if (document == null) return;

				mutations.AddComponent(document, entityState.Id, definition.Discriminator);
			});
		}

		return roots.Select(x => x.ToMenuEntry());
	}


	private static MenuNode GetOrAdd(List<MenuNode> siblings, string header)
	{
		var existing = siblings.FirstOrDefault(x => x.Header == header);
		if (existing != null) return existing;

		var node = new MenuNode(header);
		siblings.Add(node);
		return node;
	}


	private sealed class MenuNode(string header)
	{
		public string Header { get; } = header;
		public ICommand? Command { get; set; }
		public List<MenuNode> Children { get; } = [];


		public MenuEntryViewModel ToMenuEntry() =>
			new(
				Header,
				Command,
				Children.Select(x => x.ToMenuEntry())
			);
	}
}

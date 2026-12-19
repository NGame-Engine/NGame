using NGame.Editor.Core.Prefabs;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.State;



public class ComponentState(
	PrefabComponent component,
	string name
) : ReactiveObject
{
	public PrefabComponent Component { get; } = component;
	public string Name { get; } = name;
	public bool IsRecognized => Component.IsRecognized;
}

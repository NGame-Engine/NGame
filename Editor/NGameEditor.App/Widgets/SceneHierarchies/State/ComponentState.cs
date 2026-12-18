using System;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.State;



public class ComponentState(
	Guid id,
	string name,
	bool isRecognized
) : ReactiveObject
{
	public Guid Id => id;
	public string Name => name;
	public bool IsRecognized { get; } = isRecognized;
}

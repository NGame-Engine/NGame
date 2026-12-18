using ReactiveUI;

namespace NGameEditor.App.Widgets.Inspectors.CustomEditorViews;



public abstract class CustomEditorViewModel(string label) : ReactiveObject
{
	public string Label { get; } = label;
}

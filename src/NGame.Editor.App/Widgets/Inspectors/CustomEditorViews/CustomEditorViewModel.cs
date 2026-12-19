using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public abstract class CustomEditorViewModel(string label) : ReactiveObject
{
	public string Label { get; } = label;
}

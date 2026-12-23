using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class TextEditorViewModel(string? text, string label) : CustomEditorViewModel(label)
{
	public string? Text
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = text;
}

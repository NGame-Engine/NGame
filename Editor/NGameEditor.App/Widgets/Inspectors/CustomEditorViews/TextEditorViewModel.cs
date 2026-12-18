using ReactiveUI;

namespace NGameEditor.App.Widgets.Inspectors.CustomEditorViews;



public class TextEditorViewModel(string? text) : CustomEditorViewModel
{
	public string? Text
	{
		get => text;
		set => this.RaiseAndSetIfChanged(ref text, value);
	}
}

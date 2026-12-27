using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class TextEditorViewModel(
	string? text,
	string label,
	bool isReadOnly = false
) : CustomEditorViewModel(label)
{
	public string? Text
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = text;

	public bool IsReadOnly { get; } = isReadOnly;

	public Action? Commit { get; set; }
}

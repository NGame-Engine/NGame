using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class Vector2EditorViewModel(
	string x,
	string y,
	string label
) : CustomEditorViewModel(label)
{
	public string X
	{
		get => x;
		set => this.RaiseAndSetIfChanged(ref x, value);
	}

	public string Y
	{
		get => y;
		set => this.RaiseAndSetIfChanged(ref y, value);
	}
}

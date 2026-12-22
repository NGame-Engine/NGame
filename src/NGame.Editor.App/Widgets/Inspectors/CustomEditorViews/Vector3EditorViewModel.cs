using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class Vector3EditorViewModel(
	string x,
	string y,
	string z,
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

	public string Z
	{
		get => z;
		set => this.RaiseAndSetIfChanged(ref z, value);
	}
}

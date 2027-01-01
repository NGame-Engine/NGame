using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class CheckBoxEditorViewModel(bool isChecked, string label) : CustomEditorViewModel(label)
{
	public bool IsChecked
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = isChecked;
}

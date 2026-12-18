using ReactiveUI;

namespace NGameEditor.App.Widgets.Inspectors.CustomEditorViews;



public class CheckBoxEditorViewModel(bool isChecked, string label) : CustomEditorViewModel(label)
{
	public bool IsChecked
	{
		get => isChecked;
		set => this.RaiseAndSetIfChanged(ref isChecked, value);
	}
}

using System.Windows.Input;

namespace NGameEditor.App.Widgets.Inspectors.CustomEditorViews;



public class SelectableObjectEditorViewModel(
	string objectName,
	ICommand openSelector
) : CustomEditorViewModel
{
	public string ObjectName { get; set; } = objectName;

	public ICommand OpenSelector { get; set; } = openSelector;
}

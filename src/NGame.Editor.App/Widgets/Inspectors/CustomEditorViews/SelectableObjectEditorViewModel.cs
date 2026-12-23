using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class SelectableObjectEditorViewModel(
	string objectName,
	ICommand openSelector,
	string label
) : CustomEditorViewModel(label)
{
	public string ObjectName
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = objectName;

	public ICommand OpenSelector { get; } = openSelector;
}

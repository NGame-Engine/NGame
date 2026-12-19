using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class SelectableObjectEditorViewModel(
	string objectName,
	ICommand openSelector,
	string label
) : CustomEditorViewModel(label)
{
	private string _objectName = objectName;

	public string ObjectName
	{
		get => _objectName;
		set => this.RaiseAndSetIfChanged(ref _objectName, value);
	}

	public ICommand OpenSelector { get; } = openSelector;
}

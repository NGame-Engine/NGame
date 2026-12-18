using System.Collections.Generic;
using System.Windows.Input;

namespace NGameEditor.App.Widgets.Inspectors.CustomEditorViews;



public class StackPanelEditorViewModel(
	IEnumerable<CustomEditorViewModel> items,
	string label,
	ICommand? remove = null
) : CustomEditorViewModel(label)
{
	public List<CustomEditorViewModel> Items { get; } = [.. items];
	public ICommand? Remove { get; } = remove;
	public bool CanRemove => Remove != null;
}

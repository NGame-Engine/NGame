using System.Collections.Generic;

namespace NGameEditor.App.Widgets.Inspectors.CustomEditorViews;



public class StackPanelEditorViewModel(
	IEnumerable<CustomEditorViewModel> items
) : CustomEditorViewModel
{
	public List<CustomEditorViewModel> Items { get; } = [.. items];
}

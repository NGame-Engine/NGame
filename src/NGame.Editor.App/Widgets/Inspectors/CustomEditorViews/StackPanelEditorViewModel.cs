using System.Collections.Generic;
using System.Windows.Input;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class StackPanelEditorViewModel(
	IEnumerable<CustomEditorViewModel> items,
	string label,
	ICommand? remove = null
) : CustomEditorViewModel(label)
{
	public List<CustomEditorViewModel> Items { get; } = [.. items];
	public ICommand? Remove { get; } = remove;
	public bool CanRemove => Remove != null;

	public override void Dispose()
	{
		foreach (var item in Items) item.Dispose();
		base.Dispose();
	}
}

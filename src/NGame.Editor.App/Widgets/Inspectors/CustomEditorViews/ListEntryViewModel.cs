namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class ListEntryViewModel(int index, CustomEditorViewModel item)
{
	public string Index { get; } = $"#{index}";

	public CustomEditorViewModel Item { get; } = item;


	public void Dispose() => Item.Dispose();
}

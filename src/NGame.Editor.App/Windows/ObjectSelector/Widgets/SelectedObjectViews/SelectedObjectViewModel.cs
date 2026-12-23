using ReactiveUI;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.SelectedObjectViews;



public class SelectedObjectViewModel : ReactiveObject
{
	public string Name
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";

	public string KindName
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";

	public string Path
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";
}

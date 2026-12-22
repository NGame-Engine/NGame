using ReactiveUI;

namespace NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;



public class DivisionViewModel : ReactiveObject
{
	public DivisionViewModel(DivisionViewContentBase content)
	{
		Content = content;
		content.Container = this;
	}


	public double Size { get; set; }

	public DivisionViewContentBase Content { get; }

	public DivisionListViewModel? Owner { get; internal set; }
}



public abstract class DivisionViewContentBase : ReactiveObject
{
	public DivisionViewModel? Container { get; internal set; }
}

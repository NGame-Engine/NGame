using ReactiveUI;

namespace NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;



public class DivisionViewModel(
	DivisionViewContentBase content
) : ReactiveObject
{
	public double Size { get; set; }

	public DivisionViewContentBase Content { get; } = content;
}



public abstract class DivisionViewContentBase : ReactiveObject;

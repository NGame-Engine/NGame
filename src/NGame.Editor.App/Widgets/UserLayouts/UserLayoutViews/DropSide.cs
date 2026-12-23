namespace NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;



public enum DropSide
{
	Left,
	Right,
	Top,
	Bottom,
}



public static class DropSideExtensions
{
	public static bool IsHorizontal(this DropSide side) =>
			side is DropSide.Left or DropSide.Right;


	public static bool IsLeading(this DropSide side) =>
			side is DropSide.Left or DropSide.Top;
}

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
	extension(DropSide side)
	{
		public bool IsHorizontal() => side is DropSide.Left or DropSide.Right;
		public bool IsLeading() => side is DropSide.Left or DropSide.Top;
	}
}

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;



public class Orientation(DivisionOrientation divisionOrientation)
{
	public double GetPosition(Control control) =>
		divisionOrientation == DivisionOrientation.Horizontal
			? Canvas.GetLeft(control)
			: Canvas.GetTop(control);


	public void SetPosition(Control control, double position)
	{
		if (divisionOrientation == DivisionOrientation.Horizontal) Canvas.SetLeft(control, position);
		else Canvas.SetTop(control, position);
	}


	public double GetSize(Control control) =>
		divisionOrientation == DivisionOrientation.Horizontal
			? control.Bounds.Width
			: control.Bounds.Height;


	public void SetSize(Control control, double size)
	{
		if (divisionOrientation == DivisionOrientation.Horizontal) control.Width = size;
		else control.Height = size;
	}


	public double GetSecondarySize(Control control) =>
		divisionOrientation == DivisionOrientation.Horizontal
			? control.Bounds.Height
			: control.Bounds.Width;


	public void SetSecondarySize(Control control, double size)
	{
		if (divisionOrientation == DivisionOrientation.Horizontal) control.Height = size;
		else control.Width = size;
	}


	public double GetPosition(Vector vector) =>
		divisionOrientation == DivisionOrientation.Horizontal
			? vector.X
			: vector.Y;


	public Cursor GetCursor() =>
		divisionOrientation == DivisionOrientation.Horizontal
			? new Cursor(StandardCursorType.SizeWestEast)
			: new Cursor(StandardCursorType.SizeNorthSouth);
}

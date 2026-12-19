using System;
using Avalonia.Controls;
using Avalonia.Input;

namespace NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;



public partial class Resizer : UserControl
{
	private const double Thickness = 8d;
	private const double MinimumSize = 100d;

	private readonly Orientation _orientation;
	private readonly DivisionViewModel _viewModelA;
	private readonly Control _viewA;

	private readonly DivisionViewModel _viewModelB;
	private readonly DivisionView _viewB;


	public Resizer(
		Orientation orientation,
		DivisionViewModel viewModelA,
		Control viewA,
		DivisionViewModel viewModelB,
		DivisionView viewB
	)
	{
		_orientation = orientation;
		_viewModelA = viewModelA;
		_viewA = viewA;
		_viewModelB = viewModelB;
		_viewB = viewB;

		InitializeComponent();

		orientation.SetSize(this, Thickness);

		TheThumb.Cursor = orientation.GetCursor();
		TheThumb.DragStarted += SetStartPositions;
		TheThumb.DragDelta += Resize;
		TheThumb.DragCompleted += StoreStartPositions;
	}


	private static double HalfThickness => Thickness / 2;
	private double StartPositionA { get; set; }
	private double StartPositionResizer { get; set; }
	private double EndPositionB { get; set; }


	public void Realign(double position, double size)
	{
		var positionA = _orientation.GetPosition(_viewA);
		var sizeA = Math.Max(MinimumSize, position - positionA - HalfThickness);
		_orientation.SetSize(_viewA, sizeA);

		_orientation.SetPosition(this, position - HalfThickness);

		_orientation.SetPosition(_viewB, position + HalfThickness);
		var sizeB = Math.Max(MinimumSize, size - HalfThickness);
		_orientation.SetSize(_viewB, sizeB);
	}


	private void SetStartPositions(object? sender, VectorEventArgs e)
	{
		StartPositionA = _orientation.GetPosition(_viewA);
		StartPositionResizer = _orientation.GetPosition(this);
		EndPositionB = _orientation.GetPosition(_viewB) + _orientation.GetSize(_viewB);
	}


	private void Resize(object? sender, VectorEventArgs e)
	{
		var moveDelta = _orientation.GetPosition(e.Vector);
		var rawNewPosition = StartPositionResizer + moveDelta;

		var newPosition =
			Math.Clamp(
				rawNewPosition,
				StartPositionA + MinimumSize,
				EndPositionB - MinimumSize
			);

		_orientation.SetSize(_viewA, newPosition - StartPositionA - HalfThickness);
		_orientation.SetPosition(this, newPosition - HalfThickness);
		_orientation.SetPosition(_viewB, newPosition + HalfThickness);
		_orientation.SetSize(_viewB, EndPositionB - newPosition - HalfThickness);
	}


	private void StoreStartPositions(object? sender, VectorEventArgs e)
	{
		_viewModelA.Size = _orientation.GetSize(_viewA);
		_viewModelB.Size = _orientation.GetSize(_viewB);
	}
}

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using NGame.Editor;

namespace NGame.Editor.App.Widgets.Inspectors.ColorPicker;



internal sealed class ColorGradientControl : Control
{
	private static readonly Pen MarkerOuterPen = new(Brushes.Black, 1);
	private static readonly Pen MarkerInnerPen = new(Brushes.White, 2);

	private double _hue;
	private double _saturation;
	private double _value;


	public double Hue
	{
		get => _hue;
		set
		{
			_hue = value;
			InvalidateVisual();
		}
	}

	public double Saturation
	{
		get => _saturation;
		set
		{
			_saturation = Math.Clamp(value, 0, 1);
			InvalidateVisual();
		}
	}

	public double Value
	{
		get => _value;
		set
		{
			_value = Math.Clamp(value, 0, 1);
			InvalidateVisual();
		}
	}


	public event Action<double, double>? Selected;


	public override void Render(DrawingContext context)
	{
		var bounds = new Rect(Bounds.Size);
		if (bounds.Width <= 0 || bounds.Height <= 0) return;

		var hueColor = ColorMath.HsvToRgb(_hue, 1, 1, 255);
		context.FillRectangle(
			new SolidColorBrush(
				Color.FromArgb(hueColor.A, hueColor.R, hueColor.G, hueColor.B)
			),
			bounds
		);

		var whiteOverlay = new LinearGradientBrush
		{
			StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
			EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
			GradientStops =
			{
				new GradientStop(Colors.White, 0),
				new GradientStop(Colors.Transparent, 1),
			},
		};
		context.FillRectangle(whiteOverlay, bounds);

		var blackOverlay = new LinearGradientBrush
		{
			StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
			EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
			GradientStops =
			{
				new GradientStop(Colors.Transparent, 0),
				new GradientStop(Colors.Black, 1),
			},
		};
		context.FillRectangle(blackOverlay, bounds);

		var marker = new Point(
			_saturation * bounds.Width,
			(1 - _value) * bounds.Height
		);
		context.DrawEllipse(null, MarkerOuterPen, marker, 7, 7);
		context.DrawEllipse(null, MarkerInnerPen, marker, 5, 5);
	}


	protected override void OnPointerPressed(PointerPressedEventArgs e)
	{
		base.OnPointerPressed(e);

		if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;

		e.Pointer.Capture(this);
		UpdateFromPoint(e.GetPosition(this));
		e.Handled = true;
	}


	protected override void OnPointerMoved(PointerEventArgs e)
	{
		base.OnPointerMoved(e);

		if (!ReferenceEquals(e.Pointer.Captured, this)) return;

		UpdateFromPoint(e.GetPosition(this));
	}


	protected override void OnPointerReleased(PointerReleasedEventArgs e)
	{
		base.OnPointerReleased(e);

		if (ReferenceEquals(e.Pointer.Captured, this)) e.Pointer.Capture(null);
	}


	private void UpdateFromPoint(Point point)
	{
		if (Bounds.Width <= 0 || Bounds.Height <= 0) return;

		_saturation = Math.Clamp(point.X / Bounds.Width, 0, 1);
		_value = Math.Clamp(1 - (point.Y / Bounds.Height), 0, 1);
		InvalidateVisual();
		Selected?.Invoke(_saturation, _value);
	}
}

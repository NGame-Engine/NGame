using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using NGame.Editor;
using NGame.Editor.Core.Palettes;

namespace NGame.Editor.App.Widgets.Inspectors.ColorPicker;



internal sealed class ColorPickerDialog : Window
{
	private static readonly string[] RgbaLabels = ["R", "G", "B", "A"];
	private static readonly string[] HslaLabels = ["H", "S (%)", "L (%)", "A (%)"];

	private readonly ColorGradientControl _gradient;
	private readonly Border _preview;
	private readonly TextBox _hexBox;
	private readonly Slider[] _rgbaSliders = new Slider[4];
	private readonly TextBox[] _rgbaBoxes = new TextBox[4];
	private readonly Slider[] _hslaSliders = new Slider[4];
	private readonly TextBox[] _hslaBoxes = new TextBox[4];
	private readonly StackPanel _rgbaPanel;
	private readonly StackPanel _hslaPanel;
	private EditorColor _color;
	private double _hue;
	private bool _updating;


	public EditorColor? Result { get; private set; }


	public ColorPickerDialog(
		EditorColor initial,
		IReadOnlyList<EditorPalette> palettes
	)
	{
		_color = initial;
		var initialHsv = ColorMath.RgbToHsv(initial);
		_hue = initialHsv.S > 0 ? initialHsv.H : 0;

		Title = "Choose Color";
		Width = 400;
		SizeToContent = SizeToContent.Height;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		CanResize = false;
		ShowInTaskbar = false;

		_gradient = new ColorGradientControl { Height = 180 };
		_gradient.Selected += OnGradientSelected;

		_preview = new Border
		{
			Width = 48,
			Height = 24,
			BorderBrush = Brushes.Gray,
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(2),
		};
		_hexBox = new TextBox
		{
			Text = _color.ToHexString(),
			Width = 120,
		};
		_hexBox.TextChanged += OnHexTextChanged;

		var previewRow = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8,
		};
		previewRow.Children.Add(_preview);
		previewRow.Children.Add(_hexBox);

		_rgbaPanel = CreatePanel(
			RgbaLabels,
			[255, 255, 255, 255],
			_rgbaSliders,
			_rgbaBoxes
		);
		_hslaPanel = CreatePanel(
			HslaLabels,
			[360, 100, 100, 100],
			_hslaSliders,
			_hslaBoxes
		);
		_hslaPanel.IsVisible = false;
		AttachChannelEvents();

		var rgbaOption = new RadioButton
		{
			Content = "RGBA",
			GroupName = "ColorMode",
			IsChecked = true,
		};
		var hslaOption = new RadioButton
		{
			Content = "HSLA",
			GroupName = "ColorMode",
		};
		rgbaOption.Click += (_, _) => ShowHsla(false);
		hslaOption.Click += (_, _) => ShowHsla(true);

		var modeRow = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 12,
		};
		modeRow.Children.Add(rgbaOption);
		modeRow.Children.Add(hslaOption);

		var okButton = new Button
		{
			Content = "OK",
			IsDefault = true,
		};
		okButton.Click += (_, _) =>
		{
			Result = _color;
			Close();
		};

		var cancelButton = new Button
		{
			Content = "Cancel",
			IsCancel = true,
		};
		cancelButton.Click += (_, _) => Close();

		var buttons = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Spacing = 8,
		};
		buttons.Children.Add(okButton);
		buttons.Children.Add(cancelButton);

		var root = new StackPanel
		{
			Margin = new Thickness(12),
			Spacing = 10,
		};
		root.Children.Add(_gradient);
		root.Children.Add(previewRow);

		var paletteSection = CreatePaletteSection(palettes);
		if (paletteSection != null) root.Children.Add(paletteSection);

		root.Children.Add(modeRow);
		root.Children.Add(_rgbaPanel);
		root.Children.Add(_hslaPanel);
		root.Children.Add(buttons);

		Content = root;
		SyncControls();
	}


	private Control? CreatePaletteSection(IReadOnlyList<EditorPalette> palettes)
	{
		var nonEmpty = palettes
			.Where(x => x.Colors.Count > 0)
			.ToList();

		if (nonEmpty.Count == 0) return null;

		var panel = new StackPanel { Spacing = 4 };

		foreach (var palette in nonEmpty)
		{
			panel.Children.Add(
				new Label
				{
					Content = palette.Name,
					Padding = new Thickness(0),
				}
			);

			var swatches = new WrapPanel
			{
				Orientation = Orientation.Horizontal,
			};

			foreach (var color in palette.Colors)
			{
				var swatch = new Border
				{
					Width = 20,
					Height = 20,
					Margin = new Thickness(0, 0, 4, 4),
					BorderBrush = Brushes.Gray,
					BorderThickness = new Thickness(1),
					CornerRadius = new CornerRadius(2),
					Background = ToBrush(color),
					Cursor = new Cursor(StandardCursorType.Hand),
				};
				ToolTip.SetTip(swatch, color.ToHexString());

				var pickedColor = color;
				swatch.PointerPressed += (_, e) =>
				{
					if (!e.GetCurrentPoint(swatch).Properties.IsLeftButtonPressed)
					{
						return;
					}

					e.Handled = true;
					SetColor(pickedColor, updateHue: true);
				};

				swatches.Children.Add(swatch);
			}

			panel.Children.Add(swatches);
		}

		return new ScrollViewer
		{
			MaxHeight = 120,
			Content = panel,
		};
	}


	private StackPanel CreatePanel(
		string[] labels,
		double[] maximums,
		Slider[] sliders,
		TextBox[] boxes
	)
	{
		var panel = new StackPanel { Spacing = 4 };

		for (var index = 0; index < labels.Length; index++)
		{
			var row = CreateRow(
				labels[index],
				maximums[index],
				out var slider,
				out var box
			);
			sliders[index] = slider;
			boxes[index] = box;
			panel.Children.Add(row);
		}

		return panel;
	}


	private static Control CreateRow(
		string label,
		double maximum,
		out Slider slider,
		out TextBox box
	)
	{
		var row = new Grid();
		row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(44)));
		row.ColumnDefinitions.Add(
			new ColumnDefinition(new GridLength(1, GridUnitType.Star))
		);
		row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

		var text = new Label
		{
			Content = label,
			Padding = new Thickness(0),
		};
		Grid.SetColumn(text, 0);
		row.Children.Add(text);

		slider = new Slider
		{
			Minimum = 0,
			Maximum = maximum,
			TickFrequency = 1,
			IsSnapToTickEnabled = true,
		};
		Grid.SetColumn(slider, 1);
		row.Children.Add(slider);

		box = new TextBox { Width = 56 };
		Grid.SetColumn(box, 2);
		row.Children.Add(box);

		return row;
	}


	private void AttachChannelEvents()
	{
		for (var index = 0; index < 4; index++)
		{
			_rgbaSliders[index].ValueChanged += OnRgbaSliderChanged;
			_rgbaBoxes[index].TextChanged += OnRgbaBoxChanged;
			_hslaSliders[index].ValueChanged += OnHslaSliderChanged;
			_hslaBoxes[index].TextChanged += OnHslaBoxChanged;
		}
	}


	private void SyncControls(
		bool updateHex = true,
		TextBox? skipBox = null
	)
	{
		_updating = true;
		try
		{
			var hsv = ColorMath.RgbToHsv(_color);
			var hsl = ColorMath.RgbToHsl(_color);

			_gradient.Hue = _hue;
			_gradient.Saturation = hsv.S;
			_gradient.Value = hsv.V;

			double[] rgba =
			[
				_color.R,
				_color.G,
				_color.B,
				_color.A,
			];
			double[] hsla =
			[
				Math.Round(_hue),
				Math.Round(hsl.S * 100),
				Math.Round(hsl.L * 100),
				Math.Round(_color.A / 255.0 * 100),
			];

			UpdateRows(_rgbaSliders, _rgbaBoxes, rgba, skipBox);
			UpdateRows(_hslaSliders, _hslaBoxes, hsla, skipBox);

			if (updateHex && !ReferenceEquals(skipBox, _hexBox))
			{
				_hexBox.Text = _color.ToHexString();
			}

			_preview.Background = ToBrush(_color);
		}
		finally
		{
			_updating = false;
		}
	}


	private static void UpdateRows(
		Slider[] sliders,
		TextBox[] boxes,
		double[] values,
		TextBox? skipBox
	)
	{
		for (var index = 0; index < values.Length; index++)
		{
			sliders[index].Value = Math.Clamp(
				values[index],
				sliders[index].Minimum,
				sliders[index].Maximum
			);

			if (ReferenceEquals(boxes[index], skipBox)) continue;

			var text = Math.Round(values[index])
				.ToString("0", CultureInfo.InvariantCulture);
			if (boxes[index].Text != text) boxes[index].Text = text;
		}
	}


	private void SetColor(
		EditorColor color,
		bool updateHue,
		bool updateHex = true,
		TextBox? skipBox = null
	)
	{
		_color = color;

		if (updateHue)
		{
			var hsv = ColorMath.RgbToHsv(color);
			if (hsv.S > 0 && hsv.V > 0) _hue = hsv.H;
		}

		SyncControls(updateHex, skipBox);
	}


	private void OnGradientSelected(double saturation, double value)
	{
		var color = ColorMath.HsvToRgb(_hue, saturation, value, _color.A);
		SetColor(color, updateHue: false);
		_gradient.Saturation = saturation;
		_gradient.Value = value;
	}


	private void OnHexTextChanged(object? sender, TextChangedEventArgs e)
	{
		if (_updating) return;
		if (!EditorColor.TryParse(_hexBox.Text, out var color)) return;

		SetColor(color, updateHue: true, updateHex: false, skipBox: _hexBox);
	}


	private void OnRgbaSliderChanged(
		object? sender,
		RangeBaseValueChangedEventArgs e
	)
	{
		if (_updating) return;

		var index = Array.IndexOf(_rgbaSliders, sender);
		if (index < 0) return;

		SetColor(
			WithRgbaChannel(
				_color,
				index,
				(byte)Math.Round(
					Math.Clamp(e.NewValue, 0, 255),
					MidpointRounding.AwayFromZero
				)
			),
			updateHue: true
		);
	}


	private void OnRgbaBoxChanged(object? sender, TextChangedEventArgs e)
	{
		if (_updating) return;

		var index = Array.IndexOf(_rgbaBoxes, sender);
		if (index < 0) return;

		if (!byte.TryParse(
				_rgbaBoxes[index].Text,
				NumberStyles.Integer,
				CultureInfo.InvariantCulture,
				out var channel
			))
		{
			return;
		}

		SetColor(
			WithRgbaChannel(_color, index, channel),
			updateHue: true,
			skipBox: _rgbaBoxes[index]
		);
	}


	private void OnHslaSliderChanged(
		object? sender,
		RangeBaseValueChangedEventArgs e
	)
	{
		if (_updating) return;

		var index = Array.IndexOf(_hslaSliders, sender);
		if (index < 0) return;

		ApplyHsla(index, e.NewValue, skipBox: null);
	}


	private void OnHslaBoxChanged(object? sender, TextChangedEventArgs e)
	{
		if (_updating) return;

		var index = Array.IndexOf(_hslaBoxes, sender);
		if (index < 0) return;

		if (!double.TryParse(
				_hslaBoxes[index].Text,
				NumberStyles.Float,
				CultureInfo.InvariantCulture,
				out var value
			))
		{
			return;
		}

		ApplyHsla(index, value, _hslaBoxes[index]);
	}


	private void ApplyHsla(int index, double value, TextBox? skipBox)
	{
		var hsl = ColorMath.RgbToHsl(_color);
		var alpha = _color.A;

		switch (index)
		{
			case 0:
				_hue = ColorMath.NormalizeHue(value);
				SetColor(
					ColorMath.HslToRgb(_hue, hsl.S, hsl.L, alpha),
					updateHue: false,
					skipBox: skipBox
				);
				break;

			case 1:
				SetColor(
					ColorMath.HslToRgb(
						_hue,
						Math.Clamp(value / 100.0, 0, 1),
						hsl.L,
						alpha
					),
					updateHue: false,
					skipBox: skipBox
				);
				break;

			case 2:
				SetColor(
					ColorMath.HslToRgb(
						_hue,
						hsl.S,
						Math.Clamp(value / 100.0, 0, 1),
						alpha
					),
					updateHue: false,
					skipBox: skipBox
				);
				break;

			default:
				var alphaByte = (byte)Math.Clamp(
					(int)Math.Round(
						Math.Clamp(value, 0, 100) / 100.0 * 255,
						MidpointRounding.AwayFromZero
					),
					0,
					255
				);
				SetColor(
					new EditorColor(_color.R, _color.G, _color.B, alphaByte),
					updateHue: false,
					skipBox: skipBox
				);
				break;
		}
	}


	private void ShowHsla(bool show)
	{
		_rgbaPanel.IsVisible = !show;
		_hslaPanel.IsVisible = show;
	}


	private static EditorColor WithRgbaChannel(
		EditorColor color,
		int index,
		byte value
	) =>
		index switch
		{
			0 => new EditorColor(value, color.G, color.B, color.A),
			1 => new EditorColor(color.R, value, color.B, color.A),
			2 => new EditorColor(color.R, color.G, value, color.A),
			_ => new EditorColor(color.R, color.G, color.B, value),
		};


	private static SolidColorBrush ToBrush(EditorColor color) =>
		new(Color.FromArgb(color.A, color.R, color.G, color.B));
}

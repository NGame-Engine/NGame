using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using NGame.Editor;
using NGame.Engine;

namespace NGame.Engine.Editor;



internal sealed class ColorEditorView : UserControl, IDisposable
{
	private readonly TypeEditorContext _context;
	private readonly IColorPicker? _colorPicker;
	private readonly Border _swatch;
	private Color32 _color;


	public ColorEditorView(
		TypeEditorContext context,
		IColorPicker? colorPicker
	)
	{
		_context = context;
		_colorPicker = colorPicker;
		_color = ReadColor();

		_swatch = new Border
		{
			Height = 24,
			BorderBrush = Brushes.Gray,
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(2),
			Cursor = new Cursor(StandardCursorType.Hand),
		};
		_swatch.PointerPressed += OnSwatchPointerPressed;
		UpdateSwatch();

		var root = new Grid();
		var contentColumn = 0;

		if (!string.IsNullOrEmpty(context.Label))
		{
			root.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(120)));
			var label = new Label { Content = context.Label };
			Grid.SetColumn(label, 0);
			root.Children.Add(label);
			contentColumn = 1;
		}

		root.ColumnDefinitions.Add(
			new ColumnDefinition(new GridLength(1, GridUnitType.Star))
		);
		Grid.SetColumn(_swatch, contentColumn);
		root.Children.Add(_swatch);

		Content = root;
	}


	public void Dispose()
	{
		_swatch.PointerPressed -= OnSwatchPointerPressed;
	}


	private Color32 ReadColor()
	{
		var node = _context.Value.Read();
		var text = node is JsonValue value &&
			value.TryGetValue<string>(out var stringValue)
				? stringValue
				: null;

		return Color32.TryParse(text, out var color) ? color : Color32.White;
	}


	private async void OnSwatchPointerPressed(
		object? sender,
		PointerPressedEventArgs e
	)
	{
		if (!e.GetCurrentPoint(_swatch).Properties.IsLeftButtonPressed) return;
		if (_colorPicker == null) return;

		e.Handled = true;

		var result = await _colorPicker.PickColorAsync(
			new EditorColor(_color.R, _color.G, _color.B, _color.A),
			this
		);
		if (result is not { } picked) return;

		var color = new Color32(picked.R, picked.G, picked.B, picked.A);
		if (color == _color) return;

		_color = color;
		UpdateSwatch();
		_context.Value.Write(JsonValue.Create(_color.ToHexString()));
	}


	private void UpdateSwatch() =>
		_swatch.Background = new SolidColorBrush(
			Color.FromArgb(_color.A, _color.R, _color.G, _color.B)
		);
}

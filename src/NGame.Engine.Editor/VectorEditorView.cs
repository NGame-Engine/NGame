using System.Globalization;
using System.Text.Json.Nodes;
using Avalonia.Controls;
using Avalonia.Threading;
using NGame.Editor;

namespace NGame.Engine.Editor;



internal sealed class VectorEditorView : UserControl, IDisposable
{
	private static readonly string[] Axes = ["X", "Y", "Z", "W"];

	private readonly TypeEditorContext _context;
	private readonly TextBox[] _fields;
	private readonly bool _integerComponents;
	private readonly DispatcherTimer _writeTimer;


	public VectorEditorView(
		TypeEditorContext context,
		int componentCount,
		bool integerComponents
	)
	{
		_context = context;
		_integerComponents = integerComponents;
		_fields = new TextBox[componentCount];
		_writeTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(100),
		};
		_writeTimer.Tick += OnWriteTimerTick;

		var components = ReadComponents(componentCount);
		var fields = new Grid();

		for (var index = 0; index < componentCount; index++)
		{
			fields.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
			fields.ColumnDefinitions.Add(
				new ColumnDefinition(new GridLength(1, GridUnitType.Star))
			);

			var axisLabel = new Label { Content = Axes[index] };
			Grid.SetColumn(axisLabel, index * 2);
			fields.Children.Add(axisLabel);

			var textBox = new TextBox { Text = components[index] };
			textBox.TextChanged += OnFieldTextChanged;
			Grid.SetColumn(textBox, index * 2 + 1);
			fields.Children.Add(textBox);
			_fields[index] = textBox;
		}

		var root = new Grid();
		var fieldsColumn = 0;

		if (!string.IsNullOrEmpty(context.Label))
		{
			root.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(120)));
			var label = new Label { Content = context.Label };
			Grid.SetColumn(label, 0);
			root.Children.Add(label);
			fieldsColumn = 1;
		}

		root.ColumnDefinitions.Add(
			new ColumnDefinition(new GridLength(1, GridUnitType.Star))
		);
		Grid.SetColumn(fields, fieldsColumn);
		root.Children.Add(fields);

		Content = root;
	}


	public void Dispose()
	{
		_writeTimer.Stop();
		_writeTimer.Tick -= OnWriteTimerTick;

		foreach (var field in _fields) field.TextChanged -= OnFieldTextChanged;
	}


	private string[] ReadComponents(int componentCount)
	{
		var node = _context.Value.Read();
		var text = node is JsonValue value &&
			value.TryGetValue<string>(out var stringValue)
				? stringValue
				: null;

		var parts = text?.Split(';') ?? [];
		var components = new string[componentCount];

		for (var index = 0; index < componentCount; index++)
		{
			components[index] = index < parts.Length ? parts[index] : "0";
		}

		return components;
	}


	private void OnFieldTextChanged(object? sender, TextChangedEventArgs e)
	{
		_writeTimer.Stop();
		_writeTimer.Start();
	}


	private void OnWriteTimerTick(object? sender, EventArgs e)
	{
		_writeTimer.Stop();

		var parts = _fields.Select(x => x.Text ?? "").ToArray();
		if (!parts.All(IsValidComponent)) return;

		var text = string.Join(';', parts);
		_context.Value.Write(JsonValue.Create(text));
	}


	private bool IsValidComponent(string component) =>
		_integerComponents
			? int.TryParse(component, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)
			: float.TryParse(component, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
}

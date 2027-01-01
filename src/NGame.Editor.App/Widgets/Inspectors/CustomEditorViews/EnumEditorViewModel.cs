using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class EnumEditorViewModel : CustomEditorViewModel
{
	private readonly IReadOnlyList<string> _options;
	private string? _text;
	private string? _selectedOption;


	public EnumEditorViewModel(
		string? text,
		IEnumerable<string> options,
		string label
	) : base(label)
	{
		_options = [.. options];
		_text = text;
		_selectedOption = FindOption(text);

		ApplyFilter(text);
	}


	public IReadOnlyList<string> Options => _options;

	public ObservableCollectionExtended<string> FilteredOptions { get; } = [];

	public string? Text
	{
		get => _text;
		set
		{
			this.RaiseAndSetIfChanged(ref _text, value);
			ApplyFilter(value);
		}
	}

	public string? SelectedOption
	{
		get => _selectedOption;
		set
		{
			this.RaiseAndSetIfChanged(ref _selectedOption, value);
			if (value != null) Text = value;
		}
	}


	public string? FindOption(string? value) =>
		_options.FirstOrDefault(option =>
			string.Equals(option, value, StringComparison.OrdinalIgnoreCase)
		);


	private void ApplyFilter(string? filter)
	{
		var search = filter ?? "";
		var matches = _options
			.Where(option => option.Contains(search, StringComparison.OrdinalIgnoreCase))
			.ToList();

		for (var i = FilteredOptions.Count - 1; i >= 0; i--)
		{
			if (!matches.Contains(FilteredOptions[i]))
			{
				FilteredOptions.RemoveAt(i);
			}
		}

		for (var i = 0; i < matches.Count; i++)
		{
			var existingIndex = FilteredOptions.IndexOf(matches[i]);
			if (existingIndex < 0)
			{
				FilteredOptions.Insert(i, matches[i]);
			}
			else if (existingIndex != i)
			{
				FilteredOptions.Move(existingIndex, i);
			}
		}
	}
}

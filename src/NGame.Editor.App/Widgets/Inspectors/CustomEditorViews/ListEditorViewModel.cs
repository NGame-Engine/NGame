using System.Collections.ObjectModel;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.Core.Inspection;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class ListEditorViewModel : CustomEditorViewModel
{
	private readonly IListEditorOperations _operations;
	private readonly Func<EditorElement, CustomEditorViewModel> _mapEntry;
	private readonly IEditorLogger _editorLogger;

	private string _sizeText;
	private bool _isExpanded = true;


	public ListEditorViewModel(
		string label,
		string initialSize,
		IListEditorOperations operations,
		EditorElement[] initialEntries,
		Func<EditorElement, CustomEditorViewModel> mapEntry,
		IEditorLogger editorLogger
	) : base(label)
	{
		_operations = operations;
		_mapEntry = mapEntry;
		_editorLogger = editorLogger;
		_sizeText = initialSize;

		SetEntries(initialEntries);
	}


	public ObservableCollection<ListEntryViewModel> Entries { get; } = [];


	public string SizeText
	{
		get => _sizeText;
		set => this.RaiseAndSetIfChanged(ref _sizeText, value);
	}


	public bool IsExpanded
	{
		get => _isExpanded;
		set
		{
			this.RaiseAndSetIfChanged(ref _isExpanded, value);
			this.RaisePropertyChanged(nameof(ExpandGlyph));
		}
	}


	public string ExpandGlyph => IsExpanded ? "▾" : "▸";


	public void ApplySize()
	{
		if (!int.TryParse(SizeText, out var count) || count < 0)
		{
			_editorLogger.LogError(
				"Invalid list size",
				$"'{SizeText}' is not a valid non-negative number"
			);
			return;
		}

		var previousCount = _operations.Count;
		var result = _operations.SetCount(count);

		if (result.IsError)
		{
			_editorLogger.Log(result.Errors);
			return;
		}

		SizeText = _operations.Count.ToString();

		if (count != previousCount) RebuildEntries();
	}


	public void MoveEntry(int fromIndex, int toIndex)
	{
		var result = _operations.Move(fromIndex, toIndex);

		if (result.IsError)
		{
			_editorLogger.Log(result.Errors);
			return;
		}

		if (fromIndex != toIndex) RebuildEntries();
	}


	public override void Dispose()
	{
		ClearEntries();
		base.Dispose();
	}


	private void RebuildEntries() => SetEntries(_operations.BuildEntries());


	private void SetEntries(EditorElement[] elements)
	{
		ClearEntries();

		for (var index = 0; index < elements.Length; index++)
		{
			Entries.Add(new ListEntryViewModel(index, _mapEntry(elements[index])));
		}
	}


	private void ClearEntries()
	{
		foreach (var entry in Entries) entry.Dispose();
		Entries.Clear();
	}
}

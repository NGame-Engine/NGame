using Avalonia.Controls;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public partial class EnumEditorView : UserControl
{
	private bool _ignoreSelectionChange;
	private bool _selectionChanged;
	private string? _textBeforeOpen;


	public EnumEditorView()
	{
		InitializeComponent();
		Editor.DropDownOpened += OnDropDownOpened;
		Editor.DropDownClosed += OnDropDownClosed;
		Editor.SelectionChanged += OnSelectionChanged;
	}


	private void OnDropDownOpened(object? sender, EventArgs e)
	{
		if (DataContext is not EnumEditorViewModel viewModel) return;

		_selectionChanged = false;
		_textBeforeOpen = viewModel.Text;

		_ignoreSelectionChange = true;
		viewModel.SelectedOption = null;
		viewModel.Text = "";
		_ignoreSelectionChange = false;
	}


	private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
	{
		if (!_ignoreSelectionChange && Editor.SelectedItem != null)
		{
			_selectionChanged = true;
		}
	}


	private void OnDropDownClosed(object? sender, EventArgs e)
	{
		if (DataContext is not EnumEditorViewModel viewModel) return;

		if (!_selectionChanged && viewModel.SelectedOption == null)
		{
			viewModel.Text = _textBeforeOpen;
			viewModel.SelectedOption = viewModel.FindOption(_textBeforeOpen);
		}

		_textBeforeOpen = null;
		_selectionChanged = false;
	}
}

using Avalonia.Controls;
using Avalonia.Input;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public partial class TextEditorView : UserControl
{
	public TextEditorView()
	{
		InitializeComponent();

		TextBox.LostFocus += (_, _) => Commit();
		TextBox.KeyDown += OnKeyDown;
	}


	private void OnKeyDown(object? sender, KeyEventArgs e)
	{
		if (e.Key != Key.Enter) return;

		Commit();
		e.Handled = true;
	}


	private void Commit()
	{
		if (DataContext is TextEditorViewModel viewModel)
		{
			viewModel.Commit?.Invoke();
		}
	}
}

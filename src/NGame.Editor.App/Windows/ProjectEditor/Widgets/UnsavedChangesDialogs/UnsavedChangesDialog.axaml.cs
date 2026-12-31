using Avalonia.Controls;
using Avalonia.Interactivity;

namespace NGame.Editor.App.Windows.ProjectEditor.Widgets.UnsavedChangesDialogs;



public enum UnsavedChangesChoice
{
	GoBack,
	SaveAndClose,
	SaveWithoutClosing,
}



public partial class UnsavedChangesDialog : Window
{
	public UnsavedChangesDialog()
	{
		InitializeComponent();
	}


	private void OnSaveAndCloseClick(object? sender, RoutedEventArgs e) =>
		Close(UnsavedChangesChoice.SaveAndClose);


	private void OnSaveWithoutClosingClick(object? sender, RoutedEventArgs e) =>
		Close(UnsavedChangesChoice.SaveWithoutClosing);


	private void OnGoBackClick(object? sender, RoutedEventArgs e) =>
		Close(UnsavedChangesChoice.GoBack);
}

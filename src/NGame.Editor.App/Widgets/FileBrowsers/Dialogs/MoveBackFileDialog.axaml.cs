using Avalonia.Controls;
using Avalonia.Interactivity;

namespace NGame.Editor.App.Widgets.FileBrowsers.Dialogs;



public enum MoveBackDecision
{
	Cancel,
	MoveBack,
	DeleteOnly,
}



public partial class MoveBackFileDialog : Window
{
	public MoveBackFileDialog() : this("file", "current", "target", false)
	{
	}


	public MoveBackFileDialog(
		string fileName,
		string currentPath,
		string targetPath,
		bool targetExists
	)
	{
		InitializeComponent();

		MessageText.Text =
			$"Undoing the move of '{fileName}' affects a file outside the project.\n\n" +
			$"From: {currentPath}\nTo: {targetPath}";

		WarningText.IsVisible = targetExists;
		WarningText.Text =
			$"Warning: A file named '{fileName}' already exists at the target location. " +
			"Choosing \"Move file back\" will overwrite it.";

		DeleteOnlyText.Text =
			"\"Only delete file\" removes the file from the project and leaves the target location alone.";
	}


	private void OnCancelClick(object? sender, RoutedEventArgs e) =>
		Close(MoveBackDecision.Cancel);


	private void OnMoveBackClick(object? sender, RoutedEventArgs e) =>
		Close(MoveBackDecision.MoveBack);


	private void OnDeleteOnlyClick(object? sender, RoutedEventArgs e) =>
		Close(MoveBackDecision.DeleteOnly);
}

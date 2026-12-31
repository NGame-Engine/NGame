using Avalonia.Controls;
using Avalonia.Interactivity;

namespace NGame.Editor.App.Widgets.FileBrowsers.Dialogs;



public enum OverwriteFilesChoice
{
	Cancel,
	Overwrite,
}



public partial class OverwriteFilesDialog : Window
{
	public OverwriteFilesDialog() : this([])
	{
	}


	public OverwriteFilesDialog(IReadOnlyList<string> existingDestinationPaths)
	{
		InitializeComponent();

		var names = existingDestinationPaths
			.Select(Path.GetFileName)
			.ToArray();

		MessageText.Text = names.Length switch
		{
			1 => $"'{names[0]}' already exists in this folder.\nDo you want to overwrite it?",
			_ =>
				$"{names.Length} files already exist in this folder.\n" +
				$"Do you want to overwrite them?\n\n{string.Join("\n", names)}",
		};
	}


	private void OnCancelClick(object? sender, RoutedEventArgs e) =>
		Close(OverwriteFilesChoice.Cancel);


	private void OnOverwriteClick(object? sender, RoutedEventArgs e) =>
		Close(OverwriteFilesChoice.Overwrite);
}

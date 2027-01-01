using NGame.Editor.App.Widgets.FileBrowsers.Dialogs;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



public interface IFileOverwriteConfirmation
{
	Task<bool> ConfirmOverwriteAsync(
		IReadOnlyList<string> existingDestinationPaths
	);
}



public sealed class FileOverwriteConfirmation(
	IProjectEditorWindow projectEditorWindow
) : IFileOverwriteConfirmation
{
	public async Task<bool> ConfirmOverwriteAsync(
		IReadOnlyList<string> existingDestinationPaths
	)
	{
		var owner = projectEditorWindow.Window;
		if (owner == null) return false;

		var dialog = new OverwriteFilesDialog(existingDestinationPaths);
		var choice = await dialog.ShowDialog<OverwriteFilesChoice>(owner);

		return choice == OverwriteFilesChoice.Overwrite;
	}
}

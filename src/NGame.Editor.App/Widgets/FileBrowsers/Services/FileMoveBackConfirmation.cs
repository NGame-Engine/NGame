using NGame.Editor.App.Widgets.FileBrowsers.Dialogs;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



public interface IFileMoveBackConfirmation
{
	Task<MoveBackDecision> ConfirmAsync(
		string fileName,
		string currentPath,
		string targetPath,
		bool targetExists
	);
}



public sealed class FileMoveBackConfirmation(
	IProjectEditorWindow projectEditorWindow
) : IFileMoveBackConfirmation
{
	public async Task<MoveBackDecision> ConfirmAsync(
		string fileName,
		string currentPath,
		string targetPath,
		bool targetExists
	)
	{
		var owner = projectEditorWindow.Window;
		if (owner == null) return MoveBackDecision.Cancel;

		var dialog = new MoveBackFileDialog(
			fileName,
			currentPath,
			targetPath,
			targetExists
		);

		return await dialog.ShowDialog<MoveBackDecision>(owner);
	}
}

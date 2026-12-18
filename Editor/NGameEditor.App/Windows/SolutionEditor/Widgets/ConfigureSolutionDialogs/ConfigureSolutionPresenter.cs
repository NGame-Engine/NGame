using System.Threading.Tasks;
using Avalonia.Controls;
using NGameEditor.App.Shared;
using NGameEditor.App.Windows.Launcher;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.App.Windows.SolutionEditor.Data;
using ReactiveUI;
using Singulink.IO;

namespace NGameEditor.App.Windows.SolutionEditor.Widgets.ConfigureSolutionDialogs;



public interface IConfigureSolutionPresenter
{
	Task<SolutionConfig?> ConfigureSolution(Window ownerWindow, SolutionId solutionId);
}



public class ConfigureSolutionPresenter(
	IFilePickerOpener filePickerOpener,
	ISolutionConfigJsonRepository solutionConfigJsonRepository
) : IConfigureSolutionPresenter
{
	public async Task<SolutionConfig?> ConfigureSolution(Window ownerWindow, SolutionId solutionId)
	{
		var configureSolutionDialogViewModel = new ConfigureSolutionDialogViewModel();
		var dialog = new ConfigureSolutionDialog();


		configureSolutionDialogViewModel.ChooseProjectPath =
			ReactiveCommand.CreateFromTask(() => ChooseProjectPath(
					dialog,
					solutionId,
					configureSolutionDialogViewModel
				)
			);

		configureSolutionDialogViewModel.Confirm =
			ReactiveCommand.Create(() => ConfirmChoices(
					dialog,
					solutionId,
					configureSolutionDialogViewModel
				)
			);

		dialog.DataContext = configureSolutionDialogViewModel;

		var solutionConfig = await dialog.ShowDialog<SolutionConfig?>(ownerWindow);


		return solutionConfig;
	}


	private async Task ChooseProjectPath(
		Window ownerWindow,
		SolutionId solutionId,
		ConfigureSolutionDialogViewModel configureSolutionDialogViewModel
	)
	{
		var solutionPath = solutionId.SolutionFilePath.ParentDirectory;

		var filePaths =
			await filePickerOpener.OpenFilePicker(
				ownerWindow.StorageProvider,
				new OpenFileOptions
				{
					Title = "Select editor project",
					AllowMultiple = false,
					FileTypeFilter =
					[
						new FileType
						{
							Name = "C# Project",
							Patterns = ["*.csproj"]
						}
					],
					SuggestedStartLocation = solutionPath.PathExport
				}
			);

		if (filePaths.Count == 0) return;

		var projectPath = filePaths[0];
		configureSolutionDialogViewModel.EditorProjectPath = projectPath.PathExport;
	}


	private void ConfirmChoices(
		ConfigureSolutionDialog configureSolutionDialog,
		SolutionId solutionId,
		ConfigureSolutionDialogViewModel configureSolutionDialogViewModel
	)
	{
		var editorProject = FilePath.ParseAbsolute(configureSolutionDialogViewModel.EditorProjectPath);

		solutionConfigJsonRepository.Save(
			solutionId,
			new SolutionConfigJsonModel
			{
				EditorProject = editorProject.PathExport
			}
		);

		var result = new SolutionConfig(
			solutionId,
			editorProject
		);
		configureSolutionDialog.Close(result);
	}
}

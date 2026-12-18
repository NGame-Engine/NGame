using System.Threading.Tasks;
using NGameEditor.App.Shared;
using NGameEditor.App.Windows.Launcher.Data;
using ReactiveUI;

namespace NGameEditor.App.Windows.Launcher.Widgets.ProjectOperationsViews;



public class ProjectOperationsInitializer(
	ProjectOperationsViewModel projectOperationsViewModel,
	IProjectCreator projectCreator,
	ILauncherWindow launcherWindow,
	IAppWindowSwitcher appWindowSwitcher
)
{
	public void Initialize()
	{
		projectOperationsViewModel.CreateNewProject =
			ReactiveCommand.CreateFromTask(ShowCreateNewProjectDialog);

		projectOperationsViewModel.OpenExistingProject =
			ReactiveCommand.CreateFromTask(ShowOpenProjectDialog);
	}


	private async Task ShowCreateNewProjectDialog()
	{
		var projectId = await projectCreator.CreateProject();
		await appWindowSwitcher.OpenSolution(projectId);
	}


	private async Task ShowOpenProjectDialog()
	{
		var filePaths =
			await launcherWindow.AskUserToPickFile(
				new OpenFileOptions
				{
					Title = "Select project to open",
					AllowMultiple = false,
					FileTypeFilter =
					[
						new FileType
						{
							Name = "NGame Project",
							Patterns = ["*.sln"]
						}
					],
					SuggestedStartLocation = null
				}
			);

		if (filePaths.Count == 0) return;

		var solutionFilePath = filePaths[0];
		var projectId = new SolutionId(solutionFilePath);

		await appWindowSwitcher.OpenSolution(projectId);
	}
}

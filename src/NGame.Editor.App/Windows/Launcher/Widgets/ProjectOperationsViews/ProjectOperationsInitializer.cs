using System.Threading.Tasks;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Windows.Launcher.Data;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;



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
			ReactiveCommand.CreateFromTask(ShowCreateNewSolutionDialog);

		projectOperationsViewModel.OpenExistingProject =
			ReactiveCommand.CreateFromTask(ShowOpenSolutionDialog);
	}


	private async Task ShowCreateNewSolutionDialog()
	{
		var solutionId = await projectCreator.CreateSolution();
		appWindowSwitcher.OpenSolution(solutionId);
	}


	private async Task ShowOpenSolutionDialog()
	{
		var filePaths =
			await launcherWindow.AskUserToPickFile(
				new OpenFileOptions
				{
					Title = "Select solution or project to open",
					AllowMultiple = false,
					FileTypeFilter =
					[
						new FileType
						{
							Name = "NGame Solution",
							Patterns = ["*.slnx", "*.sln"]
						},
						new FileType
						{
							Name = "NGame Project",
							Patterns = ["*.csproj"]
						}
					],
					SuggestedStartLocation = null
				}
			);

		if (filePaths.Count == 0) return;

		appWindowSwitcher.OpenSolution(new SolutionId(filePaths[0]));
	}
}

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
			ReactiveCommand.CreateFromTask(ShowCreateNewProjectDialog);

		projectOperationsViewModel.OpenExistingProject =
			ReactiveCommand.CreateFromTask(ShowOpenProjectDialog);
	}


	private async Task ShowCreateNewProjectDialog()
	{
		var projectId = await projectCreator.CreateProject();
		appWindowSwitcher.OpenProject(projectId);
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
							Patterns = ["*.csproj"]
						}
					],
					SuggestedStartLocation = null
				}
			);

		if (filePaths.Count == 0) return;

		appWindowSwitcher.OpenProject(new ProjectId(filePaths[0]));
	}
}

using System;
using System.IO;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Windows.Launcher.Services;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGame.Editor.App.Windows.ProjectSettings.ProjectSettingsWindows;



public interface IProjectSettingsWindow
{
	void Open();
	void Close();
}



public class ProjectSettingsWindowContainer(
	ISolutionSessionProvider sessionProvider,
	IProjectEditorWindow projectEditorWindow,
	ISolutionUsageRepository usageRepository
) : IProjectSettingsWindow
{
	private ProjectSettingsWindow? ProjectSettingsWindow { get; set; }


	public void Open()
	{
		if (ProjectSettingsWindow != null) throw new InvalidOperationException();

		var session = sessionProvider.Current
			?? throw new InvalidOperationException("The solution is not loaded yet.");

		var solutionId = projectEditorWindow.SolutionId
			?? throw new InvalidOperationException("No solution is open.");

		var layout = session.Layout;

		var mainProjectPath = session.MainProject is { } mainProject
			? layout.ToStoredPath(mainProject)
			: null;

		var viewModel = new ProjectSettingsViewModel(
			layout,
			mainProjectPath,
			path => usageRepository.SetMainProject(solutionId, path)
		);

		ProjectSettingsWindow = new ProjectSettingsWindow { DataContext = viewModel };
		ProjectSettingsWindow.Closed += (_, _) => ProjectSettingsWindow = null;
		ProjectSettingsWindow.Show();
	}


	public void Close()
	{
		ProjectSettingsWindow?.Close();
		ProjectSettingsWindow = null;
	}
}

using System;
using NGame.Editor.App.Windows.Launcher;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGame.Editor.App.Shared;



public interface IAppWindowSwitcher
{
	void SetUp(
		ILauncherWindow launcherWindow,
		IProjectEditorWindow projectEditorWindow
	);


	void OpenLauncherWindow();
	void OpenProject(ProjectId projectId);
}



public class AppWindowSwitcher : IAppWindowSwitcher
{
	private ILauncherWindow? LauncherWindow { get; set; }
	private IProjectEditorWindow? ProjectEditorWindow { get; set; }


	public void SetUp(
		ILauncherWindow launcherWindow,
		IProjectEditorWindow projectEditorWindow
	)
	{
		LauncherWindow = launcherWindow;
		ProjectEditorWindow = projectEditorWindow;
	}


	public void OpenLauncherWindow()
	{
		if (LauncherWindow == null)
		{
			throw new InvalidOperationException("No LauncherWindow");
		}

		ProjectEditorWindow?.Close();
		LauncherWindow.Open();
	}


	public void OpenProject(ProjectId projectId)
	{
		if (ProjectEditorWindow == null)
		{
			throw new InvalidOperationException("No ProjectEditorWindow");
		}

		if (LauncherWindow == null)
		{
			throw new InvalidOperationException("No LauncherWindow");
		}

		ProjectEditorWindow.Open(projectId);
		LauncherWindow.Close();
	}
}

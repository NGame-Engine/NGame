using System;
using System.Threading.Tasks;
using NGameEditor.App.Windows.Launcher;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.App.Windows.SolutionEditor.Widgets.SolutionEditorWindows;

namespace NGameEditor.App.Shared;



public interface IAppWindowSwitcher
{
	void SetUp(
		ILauncherWindow launcherWindow,
		ISolutionEditorWindow solutionEditorWindow
	);


	void OpenLauncherWindow();
	Task OpenSolution(SolutionId solutionId);
}



public class AppWindowSwitcher : IAppWindowSwitcher
{
	private ILauncherWindow? LauncherWindow { get; set; }
	private ISolutionEditorWindow? SolutionEditorWindow { get; set; }


	public void SetUp(
		ILauncherWindow launcherWindow,
		ISolutionEditorWindow solutionEditorWindow
	)
	{
		LauncherWindow = launcherWindow;
		SolutionEditorWindow = solutionEditorWindow;
	}


	public void OpenLauncherWindow()
	{
		if (LauncherWindow == null)
		{
			throw new InvalidOperationException("No LauncherWindow");
		}

		SolutionEditorWindow?.Close();
		LauncherWindow.Open();
	}


	public async Task OpenSolution(SolutionId solutionId)
	{
		if (SolutionEditorWindow == null)
		{
			throw new InvalidOperationException("No SolutionEditorWindow");
		}

		if (LauncherWindow == null)
		{
			throw new InvalidOperationException("No LauncherWindow");
		}

		await SolutionEditorWindow.Open(solutionId);
		LauncherWindow.Close();
	}
}

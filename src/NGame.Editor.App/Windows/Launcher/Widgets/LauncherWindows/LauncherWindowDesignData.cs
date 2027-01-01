using NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;
using NGame.Editor.App.Windows.Launcher.Widgets.SolutionHistoryViews;

namespace NGame.Editor.App.Windows.Launcher.Widgets.LauncherWindows;



public static class LauncherWindowDesignData
{
	public static LauncherWindowViewModel Example { get; } =
		new(
			ProjectOperationsDesignData.ProjectOperationsExample,
			SolutionHistoryDesignData.SolutionHistoryExample
		);
}

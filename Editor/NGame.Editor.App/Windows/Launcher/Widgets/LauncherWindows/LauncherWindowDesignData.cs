using NGame.Editor.App.Windows.Launcher.Widgets.ProjectHistoryViews;
using NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;

namespace NGame.Editor.App.Windows.Launcher.Widgets.LauncherWindows;



public static class LauncherWindowDesignData
{
	public static LauncherWindowViewModel Example { get; } =
		new(
			ProjectOperationsDesignData.ProjectOperationsExample,
			ProjectHistoryDesignData.ProjectHistoryExample
		);
}

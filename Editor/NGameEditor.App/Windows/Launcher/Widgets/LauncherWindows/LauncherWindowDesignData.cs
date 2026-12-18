using NGameEditor.App.Windows.Launcher.Widgets.ProjectHistoryViews;
using NGameEditor.App.Windows.Launcher.Widgets.ProjectOperationsViews;

namespace NGameEditor.App.Windows.Launcher.Widgets.LauncherWindows;



public static class LauncherWindowDesignData
{
	public static LauncherWindowViewModel Example { get; } =
		new(
			ProjectOperationsDesignData.ProjectOperationsExample,
			ProjectHistoryDesignData.ProjectHistoryExample
		);
}

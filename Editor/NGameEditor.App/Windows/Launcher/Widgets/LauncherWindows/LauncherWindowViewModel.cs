using NGameEditor.App.Windows.Launcher.Widgets.ProjectHistoryViews;
using NGameEditor.App.Windows.Launcher.Widgets.ProjectOperationsViews;
using ReactiveUI;

namespace NGameEditor.App.Windows.Launcher.Widgets.LauncherWindows;



public class LauncherWindowViewModel(
	ProjectOperationsViewModel projectOperationsViewModel,
	ProjectHistoryViewModel projectHistoryViewModel
)
	: ReactiveObject
{

	public ProjectOperationsViewModel ProjectOperationsViewModel { get; } = projectOperationsViewModel;
	public ProjectHistoryViewModel ProjectHistoryViewModel { get; } = projectHistoryViewModel;
}

using NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;
using NGame.Editor.App.Windows.Launcher.Widgets.SolutionHistoryViews;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.LauncherWindows;



public class LauncherWindowViewModel(
	ProjectOperationsViewModel projectOperationsViewModel,
	SolutionHistoryViewModel solutionHistoryViewModel
)
	: ReactiveObject
{

	public ProjectOperationsViewModel ProjectOperationsViewModel { get; } = projectOperationsViewModel;
	public SolutionHistoryViewModel SolutionHistoryViewModel { get; } = solutionHistoryViewModel;
}

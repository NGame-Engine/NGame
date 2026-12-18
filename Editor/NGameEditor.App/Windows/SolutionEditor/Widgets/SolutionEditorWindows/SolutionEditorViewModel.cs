using System.Windows.Input;
using NGameEditor.App.Widgets.Logs.LogSummaryView;
using NGameEditor.App.Widgets.Progress.SummaryView;
using NGameEditor.App.Widgets.UserLayouts.UserLayoutViews;
using NGameEditor.App.Windows.SolutionEditor.Widgets.TopBarMenus;
using ReactiveUI;

namespace NGameEditor.App.Windows.SolutionEditor.Widgets.SolutionEditorWindows;



public class SolutionEditorViewModel(
	MenuViewModel menuViewModel,
	LogSummaryViewModel logSummaryViewModel,
	ProgressSummaryViewModel progressSummaryViewModel
)
	: ReactiveObject
{
	public MenuViewModel MenuViewModel { get; } = menuViewModel;
	public UserLayoutViewModel? UserLayout { get; set; }
	public LogSummaryViewModel LogSummaryViewModel { get; } = logSummaryViewModel;
	public ProgressSummaryViewModel ProgressSummaryViewModel { get; } = progressSummaryViewModel;

	public ICommand? SaveScene { get; set; }
}

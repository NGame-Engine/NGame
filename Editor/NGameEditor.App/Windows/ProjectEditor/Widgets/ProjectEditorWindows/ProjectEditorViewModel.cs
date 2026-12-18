using System.Windows.Input;
using NGameEditor.App.Widgets.Logs.LogSummaryView;
using NGameEditor.App.Widgets.Progress.SummaryView;
using NGameEditor.App.Widgets.UserLayouts.UserLayoutViews;
using NGameEditor.App.Windows.ProjectEditor.Widgets.TopBarMenus;
using ReactiveUI;

namespace NGameEditor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;



public class ProjectEditorViewModel(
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

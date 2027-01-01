using System.Windows.Input;
using NGame.Editor.App.Widgets.Logs.LogSummaryView;
using NGame.Editor.App.Widgets.Progress.SummaryView;
using NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.TopBarMenus;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;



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

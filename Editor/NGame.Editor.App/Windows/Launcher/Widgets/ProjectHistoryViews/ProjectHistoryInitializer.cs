using System;
using System.Reactive.Linq;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.ProjectHistoryViews;



public class ProjectHistoryInitializer(
	ProjectHistoryViewModel projectHistoryViewModel
)
{
	public void Initialize()
	{
		projectHistoryViewModel
			.WhenAnyValue(x => x.SelectedEntry)
			.Where(x => x != null)
			.Do(x => x!.OpenProject())
			.Subscribe();
	}
}

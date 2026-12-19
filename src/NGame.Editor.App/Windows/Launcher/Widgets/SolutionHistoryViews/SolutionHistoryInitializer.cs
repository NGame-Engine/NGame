using System;
using System.Reactive.Linq;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.SolutionHistoryViews;



public class SolutionHistoryInitializer(
	SolutionHistoryViewModel solutionHistoryViewModel
)
{
	public void Initialize()
	{
		solutionHistoryViewModel
			.WhenAnyValue(x => x.SelectedEntry)
			.Where(x => x != null)
			.Do(x => x!.OpenSolution())
			.Subscribe();
	}
}

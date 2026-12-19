using System;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.SolutionHistoryViews;



public static class SolutionHistoryDesignData
{
	public static SolutionHistoryViewModel SolutionHistoryExample { get; } =
		new()
		{
			SolutionUsages =
			{
				new HistoryEntryViewModel(
					"FirstProject",
					"/mypath/FirstProject.sln",
					DateTime.UnixEpoch,
					ReactiveCommand.Create(() => { })
				),

				new HistoryEntryViewModel(
					"SecondProject",
					"/another path/SecondProject.sln",
					DateTime.UnixEpoch,
					ReactiveCommand.Create(() => { })
				),

				new HistoryEntryViewModel(
					"ThirdProject",
					"/a third path/ThirdProject.sln",
					DateTime.UnixEpoch,
					ReactiveCommand.Create(() => { })
				)
			}
		};
}

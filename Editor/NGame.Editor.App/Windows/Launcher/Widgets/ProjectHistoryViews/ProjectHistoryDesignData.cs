using System;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.ProjectHistoryViews;



public static class ProjectHistoryDesignData
{
	public static ProjectHistoryViewModel ProjectHistoryExample { get; } =
		new()
		{
			ProjectUsages =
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Progress.Data;

namespace NGame.Editor.App.Widgets.Progress.SummaryView;



public class ProgressSummaryViewModelFactory(IEditorProcessService processService)
{
	public ProgressSummaryViewModel Create()
	{
		var summary = processService
			.ObserveProcesses()
			.AutoRefresh(process => process.Progress)
			.ToCollection()
			.Select(Aggregate)
			.ObserveOn(UiThreadScheduler.Capture())
			.Publish()
			.RefCount();

		return new ProgressSummaryViewModel(
			summary.Select(x => x.IsVisible),
			summary.Select(x => x.Title),
			summary.Select(x => x.Progress)
		);
	}


	private static ProgressSummary Aggregate(IReadOnlyCollection<EditorProcess> processes)
	{
		if (processes.Count == 0) return new ProgressSummary(false, "", null);

		if (processes.Count == 1)
		{
			var only = processes.First();
			return new ProgressSummary(true, only.Title, only.Progress);
		}

		var determinate = processes.Where(x => x.Progress != null).ToList();
		var progress = determinate.Count > 0
			? determinate.Sum(x => x.Progress!.Value)
			: (double?)null;

		return new ProgressSummary(true, $"{processes.Count} tasks running...", progress);
	}
}



internal sealed record ProgressSummary(bool IsVisible, string Title, double? Progress);

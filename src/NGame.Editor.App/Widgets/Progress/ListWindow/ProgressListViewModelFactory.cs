using System.Reactive.Linq;
using DynamicData;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Progress.Data;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress.ListWindow;



public class ProgressListViewModelFactory(IEditorProcessService processService)
{
	public ProgressListViewModel Create()
	{
		processService
			.ObserveProcesses()
			.Transform(Map)
			.ObserveOn(UiThreadScheduler.Capture())
			.Bind(out var entries)
			.Subscribe();

		return new ProgressListViewModel(entries);
	}


	private ProgressViewModel Map(EditorProcess process) =>
		new(process.Title, process.SubTitle, process.WhenAnyValue(x => x.Progress));
}

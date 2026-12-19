using System.Linq;
using NGame.Editor.App.Widgets.Progress.Data;

namespace NGame.Editor.App.Widgets.Progress.SummaryView;



public interface IProgressSummaryPresenter
{
	void AddProcess(EditorProcess editorProcess);
	void RemoveProcess(EditorProcess editorProcess);
}



public class ProgressSummaryPresenter(
	ProgressSummaryViewModel progressSummaryViewModel,
	IEditorProcessService editorProcessService
) : IProgressSummaryPresenter
{
	public void AddProcess(EditorProcess editorProcess)
	{
		editorProcess.ProgressUpdated += UpdateProgress;
		UpdateView();
	}


	public void RemoveProcess(EditorProcess editorProcess)
	{
		editorProcess.ProgressUpdated -= UpdateProgress;
		UpdateView();
	}


	private void UpdateProgress(double? _) => UpdateView();


	private void UpdateView()
	{
		var editorProcesses = editorProcessService.GetAll();

		if (editorProcesses.Count == 0)
		{
			progressSummaryViewModel.IsVisible = false;
			return;
		}

		if (editorProcesses.Count == 1)
		{
			var onlyEditorProcess = editorProcesses[0];
			progressSummaryViewModel.IsVisible = true;
			progressSummaryViewModel.Title = onlyEditorProcess.Title;
			progressSummaryViewModel.Progress = onlyEditorProcess.Progress;
			return;
		}

		progressSummaryViewModel.IsVisible = true;
		progressSummaryViewModel.Title =
			$"{editorProcesses.Count} tasks running...";

		var hasDeterminateProgress =
			editorProcesses.Any(x => x.Progress != null);

		progressSummaryViewModel.Progress =
			hasDeterminateProgress
				? editorProcesses
					.Where(x => x.Progress != null)
					.Sum(x => x.Progress!.Value)
				: null;
	}
}

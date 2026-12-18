using System.Collections.Generic;
using NGame.Editor.App.Widgets.Progress.Data;

namespace NGame.Editor.App.Widgets.Progress.ListWindow;



public interface IProgressListPresenter
{
	void AddProcess(EditorProcess editorProcess);
	void RemoveProcess(EditorProcess editorProcess);
}



public class ProgressListPresenter(
	ProgressListViewModel editorProcessListViewModel
) : IProgressListPresenter
{
	private readonly Dictionary<EditorProcess, ProgressViewModel> _editorProcessViewModels = [];


	public void AddProcess(EditorProcess editorProcess)
	{
		var entryViewModel =
			new ProgressViewModel(
				editorProcess.Title,
				editorProcess.SubTitle,
				editorProcess.Progress
			);

		editorProcess.ProgressUpdated += entryViewModel.SetProgress;
		_editorProcessViewModels.Add(editorProcess, entryViewModel);
		editorProcessListViewModel.Entries.Add(entryViewModel);
	}


	public void RemoveProcess(EditorProcess editorProcess)
	{
		var entryViewModel = _editorProcessViewModels[editorProcess];
		editorProcess.ProgressUpdated -= entryViewModel.SetProgress;
		_editorProcessViewModels.Remove(editorProcess);
		editorProcessListViewModel.Entries.Remove(entryViewModel);
	}
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace NGame.Editor.App.Widgets.Progress.Data;



public interface IEditorProcessService
{
	event Action<EditorProcess>? ProcessAdded;
	event Action<EditorProcess>? ProcessRemoved;

	List<EditorProcess> GetAll();


	/// <summary>
	/// Shows a process that will be removed again when the resulting
	/// <see cref="EditorProcess"/> is disposed.
	/// </summary>
	EditorProcess ShowProcess(string title, string subTitle = "", double? progress = null);
}



public class EditorProcessService : IEditorProcessService
{
	private readonly List<EditorProcess> _editorProcesses = [];


	public event Action<EditorProcess>? ProcessAdded;
	public event Action<EditorProcess>? ProcessRemoved;


	public List<EditorProcess> GetAll() => _editorProcesses.ToList();


	public EditorProcess ShowProcess(string title, string subTitle = "", double? progress = null)
	{
		var editorProcess = new EditorProcess(
			title,
			subTitle,
			progress,
			RemoveProcess
		);

		AddProcess(editorProcess);
		return editorProcess;
	}


	private void AddProcess(EditorProcess editorProcess)
	{
		_editorProcesses.Add(editorProcess);
		ProcessAdded?.Invoke(editorProcess);
	}


	private void RemoveProcess(EditorProcess editorProcess)
	{
		_editorProcesses.Remove(editorProcess);
		ProcessRemoved?.Invoke(editorProcess);
	}
}

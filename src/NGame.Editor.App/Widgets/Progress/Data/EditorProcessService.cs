using System;
using System.Reactive.Linq;
using DynamicData;

namespace NGame.Editor.App.Widgets.Progress.Data;



public interface IEditorProcessService
{
	IObservable<IChangeSet<EditorProcess>> ObserveProcesses();

	EditorProcess ShowProcess(string title, string subTitle = "", double? progress = null);
}



public class EditorProcessService : IEditorProcessService
{
	private readonly SourceList<EditorProcess> _processes = new();
	private readonly IObservable<IChangeSet<EditorProcess>> _observableProcesses;


	public EditorProcessService()
	{
		_observableProcesses = _processes.Connect().Publish().RefCount();
	}


	public IObservable<IChangeSet<EditorProcess>> ObserveProcesses() => _observableProcesses;


	public EditorProcess ShowProcess(string title, string subTitle = "", double? progress = null)
	{
		var process = new EditorProcess(title, subTitle, progress, RemoveProcess);
		_processes.Add(process);
		return process;
	}


	private void RemoveProcess(EditorProcess process) => _processes.Remove(process);
}

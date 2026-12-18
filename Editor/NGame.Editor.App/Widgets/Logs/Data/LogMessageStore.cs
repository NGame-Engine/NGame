using System;
using System.Reactive.Linq;
using DynamicData;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Logs.Data;



public interface ILogMessageStore
{
	IObservable<IChangeSet<LogMessage>> ObserveMessages();
	IObservable<LogMessage?> ObserveSelectedLogMessage();
	void Add(LogMessage logMessage);
	void Clear();
	void SelectEntry(LogMessage logMessage);
}



public class LogMessageStore : ILogMessageStore
{
	private readonly SourceList<LogMessage> _logMessages = new();
	private readonly IObservable<IChangeSet<LogMessage>> _observableMessages;
	private readonly ReactiveProperty<LogMessage> _selectedLogMessage = new();


	public LogMessageStore()
	{
		_observableMessages = _logMessages.Connect().Publish().RefCount();
	}


	public IObservable<IChangeSet<LogMessage>> ObserveMessages() => _observableMessages;
	public IObservable<LogMessage?> ObserveSelectedLogMessage() => _selectedLogMessage;
	public void Add(LogMessage logMessage) => _logMessages.Add(logMessage);
	public void Clear() => _logMessages.Clear();
	public void SelectEntry(LogMessage logMessage) => _selectedLogMessage.Value = logMessage;
}

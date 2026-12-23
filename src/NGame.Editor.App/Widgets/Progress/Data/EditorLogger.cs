using Avalonia.Threading;
using ErrorOr;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Widgets.Logs.Data;

namespace NGame.Editor.App.Widgets.Progress.Data;



public interface IEditorLogger
{
	void Log(LogLevel level, string title, string description);
}



public static class EditorLoggerExtensions
{
	extension(IEditorLogger editorLogger)
	{
		public void LogInfo(string title) =>
			editorLogger.Log(LogLevel.Information, title, "");


		public void LogInfo(string title, string description) =>
			editorLogger.Log(LogLevel.Information, title, description);


		public void LogWarning(string title) =>
			editorLogger.Log(LogLevel.Warning, title, "");


		public void LogWarning(string title, string description) =>
			editorLogger.Log(LogLevel.Warning, title, description);


		public void LogError(string title) =>
			editorLogger.Log(LogLevel.Error, title, "");


		public void LogError(string title, string description) =>
			editorLogger.Log(LogLevel.Error, title, description);


		public void Log(IEnumerable<Error> errors)
		{
			foreach (var error in errors)
			{
				editorLogger.LogError(error.Code, error.Description);
			}
		}
	}
}



public class EditorLogger(
	IDispatcher dispatcher,
	ILogMessageStore logMessageStore
) : IEditorLogger
{
	public void Log(LogLevel level, string title, string description)
	{
		var logMessage = new LogMessage(level, DateTime.Now, title, description);
		dispatcher.Post(() => logMessageStore.Add(logMessage));
	}
}

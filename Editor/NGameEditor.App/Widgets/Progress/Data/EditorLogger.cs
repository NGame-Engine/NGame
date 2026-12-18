using System;
using Avalonia.Threading;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.Logs.Data;

namespace NGameEditor.App.Widgets.Progress.Data;



public interface IEditorLogger
{
	void Log(LogLevel level, string title, string description);
}



public static class EditorLoggerExtensions
{
	public static void LogInfo(this IEditorLogger editorLogger, string title) =>
		editorLogger.Log(LogLevel.Information, title, "");


	public static void LogInfo(this IEditorLogger editorLogger, string title, string description) =>
		editorLogger.Log(LogLevel.Information, title, description);


	public static void LogWarning(this IEditorLogger editorLogger, string title) =>
		editorLogger.Log(LogLevel.Warning, title, "");


	public static void LogWarning(this IEditorLogger editorLogger, string title, string description) =>
		editorLogger.Log(LogLevel.Warning, title, description);


	public static void LogError(this IEditorLogger editorLogger, string title) =>
		editorLogger.Log(LogLevel.Error, title, "");


	public static void LogError(this IEditorLogger editorLogger, string title, string description) =>
		editorLogger.Log(LogLevel.Error, title, description);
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

using System;
using Microsoft.Extensions.Logging;

namespace NGame.Editor.App.Widgets.Logs.Data;



public class LogMessage(
	LogLevel level,
	DateTime time,
	string title,
	string description
)
{
	public LogLevel Level { get; } = level;
	public DateTime Time { get; } = time;
	public string Title { get; } = title;
	public string Description { get; } = description;
}



public static class LogMessageExtensions
{
	public static string GetIcon(this LogMessage logMessage) =>
		logMessage.Level switch
		{
			LogLevel.Trace => "🗨",
			LogLevel.Debug => "🗨",
			LogLevel.Information => "🗨",
			LogLevel.Warning => "⚠",
			LogLevel.Error => "⛔",
			LogLevel.Critical => "⛔",
			_ => throw new ArgumentOutOfRangeException(nameof(logMessage))
		};
}

using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Configuration;

namespace NGame.Platform.Android.Applications;



public static class AndroidLoggerInstaller
{
	public static ILoggingBuilder AddAndroidLogger(
		this ILoggingBuilder builder
	)
	{
		builder.AddConfiguration();

		builder.Services.TryAddEnumerable(
			ServiceDescriptor.Singleton<ILoggerProvider, AndroidLoggerProvider>());

		return builder;
	}
}



public sealed class AndroidLogger(string name) : ILogger
{
	public IDisposable? BeginScope<TState>(TState state) where TState : notnull => default!;


	public bool IsEnabled(LogLevel logLevel) => true;


	public void Log<TState>(
		LogLevel logLevel,
		EventId eventId,
		TState state,
		Exception? exception,
		Func<TState, Exception?, string> formatter
	)
	{
		var text = formatter(state, exception);

		_ = logLevel switch
		{
			LogLevel.Trace => global::Android.Util.Log.Verbose(name, text),
			LogLevel.Debug => global::Android.Util.Log.Debug(name, text),
			LogLevel.Information => global::Android.Util.Log.Info(name, text),
			LogLevel.Warning => global::Android.Util.Log.Warn(name, text),
			LogLevel.Error => global::Android.Util.Log.Error(name, text),
			LogLevel.Critical => global::Android.Util.Log.Wtf(name, text),
			_ => global::Android.Util.Log.Debug(name, text),
		};
	}
}



public sealed class AndroidLoggerProvider : ILoggerProvider
{
	private readonly ConcurrentDictionary<string, AndroidLogger> _loggers =
		new(StringComparer.OrdinalIgnoreCase);


	public ILogger CreateLogger(string categoryName) =>
		_loggers.GetOrAdd(categoryName, name => new AndroidLogger(name));


	public void Dispose()
	{
		_loggers.Clear();
	}
}

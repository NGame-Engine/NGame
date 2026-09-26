using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;

namespace NGame.UpdateLoop;



internal partial class UpdateableLogger(ILogger<UpdateableLogger> logger)
{
	private readonly List<Timing> _timings = [];
	private readonly Stopwatch _stopwatch = new();

	private DateTime _nextLog;
	private bool _isMeasuring;
	private Timing? _currentTiming;


	[Conditional("DEBUG")]
	public void StartNewSet()
	{
		_isMeasuring = DateTime.UtcNow > _nextLog;
		if (!_isMeasuring) return;

		_stopwatch.Restart();
		_timings.Clear();
	}


	[Conditional("DEBUG")]
	public void StartMeasurement(IUpdateable updatable)
	{
		if (!_isMeasuring) return;
		_currentTiming = new Timing(updatable, _stopwatch.Elapsed);
	}


	[Conditional("DEBUG")]
	public void FinishMeasurement()
	{
		if (!_isMeasuring) return;
		_currentTiming!.EndTime = _stopwatch.Elapsed;
		_timings.Add(_currentTiming);
		_currentTiming = null;
	}


	[Conditional("DEBUG")]
	public void LogSetResults()
	{
		if (!_isMeasuring) return;

		var stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();

		foreach (var timing in _timings)
		{
			var timeTaken = timing.EndTime - timing.StartTime;
			stringBuilder.Append($"{timeTaken.TotalMicroseconds:N2}μs".PadLeft(12));
			stringBuilder.Append(' ');

			var name = GetTypeName(timing.Updateable);
			stringBuilder.AppendLine(name);
		}

		var logContent = stringBuilder.ToString();
		LogUpdateableTimings(logger, logContent);

		_nextLog = DateTime.UtcNow.AddSeconds(1);
	}


	[LoggerMessage(LogLevel.Information, "Updateable Timings {content}")]
	static partial void LogUpdateableTimings(
		ILogger<UpdateableLogger> logger,
		string content
	);


	private static string GetTypeName(IUpdateable updateable)
	{
		var type = updateable.GetType();
		var name = type.Name;
		if (!type.IsGenericType) return name;

		var genericTypeNames =
			type
				.GetGenericArguments()
				.Select(x => x.Name);
		return
			name[..name.IndexOf('`')] +
			$"<{string.Join(", ", genericTypeNames)}>";
	}



	private class Timing(IUpdateable updateable, TimeSpan startTime)
	{
		public IUpdateable Updateable { get; } = updateable;
		public TimeSpan StartTime { get; } = startTime;
		public TimeSpan EndTime { get; set; }
	}
}

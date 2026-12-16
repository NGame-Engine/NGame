using System.Collections.Concurrent;
using NGame.Engine;

namespace NGame.Parallelism;



internal sealed class ContinuationQueue(Time time) : IContinuationQueue
{
	private readonly ConcurrentQueue<Action> _updateLoopActions = new();
	private readonly List<TimeAwaiter> _simulatedTimeAwaiters = [];
	private readonly List<TimeAwaiter> _realtimeAwaiters = [];


	public void Enqueue(Action action) => _updateLoopActions.Enqueue(action);


	public bool IsSimulatedTimeReached(TimeSpan target) => time.TotalTime >= target;

	public bool IsRealtimeReached(TimeSpan target) => time.TotalTimeUnscaled >= target;


	public void RegisterSimulatedTimeAwaiter(
		TimeSpan targetTime,
		Action continuation
	) =>
		_simulatedTimeAwaiters.Add(new TimeAwaiter(targetTime, continuation));


	public void RegisterRealtimeAwaiter(TimeSpan targetTime, Action continuation) =>
		_realtimeAwaiters.Add(new TimeAwaiter(targetTime, continuation));


	public void Update()
	{
		ProcessAwaiters(_simulatedTimeAwaiters, IsSimulatedTimeReached);
		ProcessAwaiters(_realtimeAwaiters, IsRealtimeReached);

		while (_updateLoopActions.TryDequeue(out var action))
		{
			action();
		}
	}


	private static void ProcessAwaiters(
		List<TimeAwaiter> awaiters,
		Func<TimeSpan, bool> isCompleted
	)
	{
		if (awaiters.Count == 0) return;

		for (var i = 0; i < awaiters.Count; i++)
		{
			var awaiter = awaiters[i];

			if (awaiter.Completed) continue;

			if (!isCompleted(awaiter.TargetTime)) continue;

			awaiter.Completed = true;
			awaiters[i] = awaiter;

			awaiter.Continuation();
		}

		awaiters.RemoveAll(x => x.Completed);
	}



	private sealed class TimeAwaiter(TimeSpan targetTime, Action continuation)
	{
		public TimeSpan TargetTime { get; } = targetTime;
		public Action Continuation { get; } = continuation;
		public bool Completed { get; set; }
	}
}

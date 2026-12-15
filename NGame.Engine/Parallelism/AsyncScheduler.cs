using System.Collections.Concurrent;
using NGame.Engine;
using NGame.UpdateLoop;

namespace NGame.Parallelism;



public interface IAsyncScheduler
{
	FrameAwaitable WaitNextFrame();
	SimulatedTimeAwaitable WaitSimulated(TimeSpan duration);
	RealtimeAwaitable WaitRealtime(TimeSpan duration);
	ThreadAwaitable<T> RunOnThread<T>(Func<T> work);


	ThreadAwaitable<T> RunOnThread<T>(
		Func<CancellationToken, T> work,
		CancellationToken cancellationToken = default
	);


	ThreadAwaitable<T> RunOnThread<T>(Func<Task<T>> work);


	ThreadAwaitable<T> RunOnThread<T>(
		Func<CancellationToken, Task<T>> work,
		CancellationToken cancellationToken = default
	);


	ThreadAwaitable RunOnThread(Func<Task> work);


	ThreadAwaitable RunOnThread(
		Func<CancellationToken, Task> work,
		CancellationToken cancellationToken = default
	);
}



public class AsyncScheduler(
	Time time,
	UpdateLoopSynchronizationContext synchronizationContext
) : IUpdateable, IAsyncScheduler
{
	private readonly ConcurrentQueue<Action> _updateLoopActions = new();
	private readonly List<TimeAwaiter> _simulatedTimeAwaiters = [];
	private readonly List<TimeAwaiter> _realtimeAwaiters = [];


	public FrameAwaitable WaitNextFrame() => new(this);


	public SimulatedTimeAwaitable WaitSimulated(TimeSpan duration) =>
		new(this, time.TotalTime + duration);


	public RealtimeAwaitable WaitRealtime(TimeSpan duration) =>
		new(this, time.TotalTimeUnscaled + duration);


	public ThreadAwaitable<T> RunOnThread<T>(Func<T> work) =>
		new(this, _ => work(), default);


	public ThreadAwaitable<T> RunOnThread<T>(
		Func<CancellationToken, T> work,
		CancellationToken cancellationToken = default
	) =>
		new(this, work, cancellationToken);


	public ThreadAwaitable<T> RunOnThread<T>(Func<Task<T>> work) =>
		new(this, _ => work(), default);


	public ThreadAwaitable<T> RunOnThread<T>(
		Func<CancellationToken, Task<T>> work,
		CancellationToken cancellationToken = default
	) =>
		new(this, work, cancellationToken);


	public ThreadAwaitable RunOnThread(Func<Task> work) =>
		new(this, _ => work(), default);


	public ThreadAwaitable RunOnThread(
		Func<CancellationToken, Task> work,
		CancellationToken cancellationToken = default
	) =>
		new(this, work, cancellationToken);


	internal void Enqueue(Action action) => _updateLoopActions.Enqueue(action);

	internal bool IsSimulatedTimeReached(TimeSpan target) => time.TotalTime >= target;

	internal bool IsRealtimeReached(TimeSpan target) => time.TotalTimeUnscaled >= target;


	internal void RegisterSimulatedTimeAwaiter(
		TimeSpan targetTime,
		Action continuation
	) =>
		_simulatedTimeAwaiters.Add(new TimeAwaiter(targetTime, continuation));


	internal void RegisterRealtimeAwaiter(TimeSpan targetTime, Action continuation) =>
		_realtimeAwaiters.Add(new TimeAwaiter(targetTime, continuation));


	public void Update()
	{
		synchronizationContext.Update();

		ProcessAwaiters(_simulatedTimeAwaiters, t => time.TotalTime >= t);
		ProcessAwaiters(_realtimeAwaiters, t => time.TotalTimeUnscaled >= t);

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

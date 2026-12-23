using NGame.Engine;
using NGame.UpdateLoop;

namespace NGame.Parallelism;



internal class AsyncScheduler(
	Time time,
	UpdateLoopSynchronizationContext synchronizationContext,
	IContinuationQueue continuationQueue
) : IUpdateable, IAsyncScheduler
{
	public FrameAwaitable WaitNextFrame() => new(continuationQueue);


	public SimulatedTimeAwaitable WaitSimulated(TimeSpan duration) =>
		new(continuationQueue, time.TotalTime + duration);


	public RealtimeAwaitable WaitRealtime(TimeSpan duration) =>
		new(continuationQueue, time.TotalTimeUnscaled + duration);


	public ThreadAwaitable<T> RunOnThread<T>(Func<T> work) =>
		new(continuationQueue, _ => work(), CancellationToken.None);


	public ThreadAwaitable<T> RunOnThread<T>(
		Func<CancellationToken, T> work,
		CancellationToken cancellationToken = default
	) =>
		new(continuationQueue, work, cancellationToken);


	public ThreadAwaitable<T> RunOnThread<T>(Func<Task<T>> work) =>
		new(continuationQueue, _ => work(), CancellationToken.None);


	public ThreadAwaitable<T> RunOnThread<T>(
		Func<CancellationToken, Task<T>> work,
		CancellationToken cancellationToken = default
	) =>
		new(continuationQueue, work, cancellationToken);


	public ThreadAwaitable RunOnThread(Func<Task> work) =>
		new(continuationQueue, _ => work(), CancellationToken.None);


	public ThreadAwaitable RunOnThread(
		Func<CancellationToken, Task> work,
		CancellationToken cancellationToken = default
	) =>
		new(continuationQueue, work, cancellationToken);


	public void Update()
	{
		synchronizationContext.Update();
		continuationQueue.Update();
	}
}

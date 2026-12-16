using NGame.Parallelism;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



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

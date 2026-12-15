using System.Runtime.CompilerServices;

namespace NGame.Parallelism;


public readonly struct ThreadAwaitable<T> : INotifyCompletion
{
	private readonly AsyncScheduler _scheduler;
	private readonly Task<T> _task;


	internal ThreadAwaitable(AsyncScheduler scheduler, Func<CancellationToken, T> work, CancellationToken cancellationToken)
	{
		_scheduler = scheduler;
		_task = Start(work, cancellationToken);
	}


	internal ThreadAwaitable(AsyncScheduler scheduler, Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken)
	{
		_scheduler = scheduler;
		_task = Start(work, cancellationToken);
	}


	private static Task<T> Start(Func<CancellationToken, T> work, CancellationToken cancellationToken) =>
		Task.Run(() => work(cancellationToken), cancellationToken);


	private static Task<T> Start(Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken) =>
		Task.Run(() => work(cancellationToken), cancellationToken);


	public ThreadAwaitable<T> GetAwaiter() => this;

	public bool IsCompleted => _task.IsCompleted;


	public void OnCompleted(Action continuation)
	{
		var scheduler = _scheduler;

		_task.ContinueWith(
			_ => scheduler.Enqueue(continuation),
			CancellationToken.None,
			TaskContinuationOptions.ExecuteSynchronously,
			TaskScheduler.Default
		);
	}


	public T GetResult() =>
		_task.GetAwaiter().GetResult();
}



public readonly struct ThreadAwaitable : INotifyCompletion
{
	private readonly AsyncScheduler _scheduler;
	private readonly Task _task;


	internal ThreadAwaitable(AsyncScheduler scheduler, Func<CancellationToken, Task> work, CancellationToken cancellationToken)
	{
		_scheduler = scheduler;
		_task = Task.Run(() => work(cancellationToken), cancellationToken);
	}


	public ThreadAwaitable GetAwaiter() => this;

	public bool IsCompleted => _task.IsCompleted;


	public void OnCompleted(Action continuation)
	{
		var scheduler = _scheduler;

		_task.ContinueWith(
			_ => scheduler.Enqueue(continuation),
			CancellationToken.None,
			TaskContinuationOptions.ExecuteSynchronously,
			TaskScheduler.Default
		);
	}


	public void GetResult() =>
		_task.GetAwaiter().GetResult();
}

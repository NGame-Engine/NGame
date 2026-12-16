using System.Runtime.CompilerServices;
using NGame.Engine;

namespace NGame.Parallelism;


public readonly struct ThreadAwaitable<T> : INotifyCompletion
{
	private readonly IContinuationQueue _queue;
	private readonly Task<T> _task;


	internal ThreadAwaitable(IContinuationQueue queue, Func<CancellationToken, T> work, CancellationToken cancellationToken)
	{
		_queue = queue;
		_task = Start(work, cancellationToken);
	}


	internal ThreadAwaitable(IContinuationQueue queue, Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken)
	{
		_queue = queue;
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
		var queue = _queue;

		_task.ContinueWith(
			_ => queue.Enqueue(continuation),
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
	private readonly IContinuationQueue _queue;
	private readonly Task _task;


	internal ThreadAwaitable(IContinuationQueue queue, Func<CancellationToken, Task> work, CancellationToken cancellationToken)
	{
		_queue = queue;
		_task = Task.Run(() => work(cancellationToken), cancellationToken);
	}


	public ThreadAwaitable GetAwaiter() => this;

	public bool IsCompleted => _task.IsCompleted;


	public void OnCompleted(Action continuation)
	{
		var queue = _queue;

		_task.ContinueWith(
			_ => queue.Enqueue(continuation),
			CancellationToken.None,
			TaskContinuationOptions.ExecuteSynchronously,
			TaskScheduler.Default
		);
	}


	public void GetResult() =>
		_task.GetAwaiter().GetResult();
}

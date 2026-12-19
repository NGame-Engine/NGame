using System.Runtime.CompilerServices;
using NGame.Engine;

namespace NGame.Parallelism;


public readonly struct RealtimeAwaitable : INotifyCompletion
{
	private readonly IContinuationQueue _queue;
	private readonly TimeSpan _targetTime;


	internal RealtimeAwaitable(IContinuationQueue queue, TimeSpan targetTime)
	{
		_queue = queue;
		_targetTime = targetTime;
	}


	public RealtimeAwaitable GetAwaiter() => this;

	public bool IsCompleted => false;


	public void OnCompleted(Action continuation)
	{
		if (_queue.IsRealtimeReached(_targetTime))
		{
			_queue.Enqueue(continuation);
			return;
		}

		_queue.RegisterRealtimeAwaiter(_targetTime, continuation);
	}


	public void GetResult() { }
}

using System.Runtime.CompilerServices;
using NGame.Engine;

namespace NGame.Parallelism;


public readonly struct SimulatedTimeAwaitable : INotifyCompletion
{
	private readonly IContinuationQueue _queue;
	private readonly TimeSpan _targetTime;


	internal SimulatedTimeAwaitable(IContinuationQueue queue, TimeSpan targetTime)
	{
		_queue = queue;
		_targetTime = targetTime;
	}


	public SimulatedTimeAwaitable GetAwaiter() => this;

	public bool IsCompleted => false;


	public void OnCompleted(Action continuation)
	{
		if (_queue.IsSimulatedTimeReached(_targetTime))
		{
			_queue.Enqueue(continuation);
			return;
		}

		_queue.RegisterSimulatedTimeAwaiter(_targetTime, continuation);
	}


	public void GetResult() { }
}

using System.Runtime.CompilerServices;
using NGame.Engine;

namespace NGame.Parallelism;


public readonly struct FrameAwaitable : INotifyCompletion
{
	private readonly IContinuationQueue _queue;


	internal FrameAwaitable(IContinuationQueue queue)
	{
		_queue = queue;
	}


	public FrameAwaitable GetAwaiter() => this;

	public bool IsCompleted => false;


	public void OnCompleted(Action continuation) =>
		_queue.Enqueue(continuation);

	public void GetResult() { }
}

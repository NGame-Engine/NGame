using System.Collections.Concurrent;

namespace NGame.Parallelism;


	public class UpdateLoopSynchronizationContext : SynchronizationContext
	{
		private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> _queue = new();


		public override void Post(SendOrPostCallback callback, object? state) =>
			_queue.Enqueue((callback, state));

		public override void Send(SendOrPostCallback callback, object? state) =>
			callback(state);


		public void Update()
		{
			while (_queue.TryDequeue(out var item))
			{
				item.Callback(item.State);
			}
		}
	}

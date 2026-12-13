using System.Runtime.CompilerServices;

namespace NGame.Parallelism;


	public readonly struct FrameAwaitable : INotifyCompletion
	{
		private readonly AsyncScheduler _scheduler;


		internal FrameAwaitable(AsyncScheduler scheduler)
		{
			_scheduler = scheduler;
		}


		public FrameAwaitable GetAwaiter() => this;

		public bool IsCompleted => false;


		public void OnCompleted(Action continuation) =>
			_scheduler.Enqueue(continuation);

		public void GetResult() { }
	}

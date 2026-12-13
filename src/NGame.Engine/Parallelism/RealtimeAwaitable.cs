using System.Runtime.CompilerServices;

namespace NGame.Parallelism;


	public readonly struct RealtimeAwaitable : INotifyCompletion
	{
		private readonly AsyncScheduler _scheduler;
		private readonly TimeSpan _targetTime;


		internal RealtimeAwaitable(AsyncScheduler scheduler, TimeSpan targetTime)
		{
			_scheduler = scheduler;
			_targetTime = targetTime;
		}


		public RealtimeAwaitable GetAwaiter() => this;

		public bool IsCompleted => false;


		public void OnCompleted(Action continuation)
		{
			if (_scheduler.IsRealtimeReached(_targetTime))
			{
				_scheduler.Enqueue(continuation);
				return;
			}

			_scheduler.RegisterRealtimeAwaiter(_targetTime, continuation);
		}


		public void GetResult() { }
	}

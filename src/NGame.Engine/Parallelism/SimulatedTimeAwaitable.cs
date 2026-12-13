using System.Runtime.CompilerServices;

namespace NGame.Parallelism;


	public readonly struct SimulatedTimeAwaitable : INotifyCompletion
	{
		private readonly AsyncScheduler _scheduler;
		private readonly TimeSpan _targetTime;


		internal SimulatedTimeAwaitable(AsyncScheduler scheduler, TimeSpan targetTime)
		{
			_scheduler = scheduler;
			_targetTime = targetTime;
		}


		public SimulatedTimeAwaitable GetAwaiter() => this;

		public bool IsCompleted => false;


		public void OnCompleted(Action continuation)
		{
			if (_scheduler.IsSimulatedTimeReached(_targetTime))
			{
				_scheduler.Enqueue(continuation);
				return;
			}

			_scheduler.RegisterSimulatedTimeAwaiter(_targetTime, continuation);
		}


		public void GetResult() { }
	}

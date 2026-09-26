using System.Diagnostics;
using Microsoft.Extensions.Options;
using NGame.Engine;

namespace NGame.UpdateLoop;



public interface IUpdateTimer
{
	bool IsStopped { get; set; }
	void Add(IUpdateable updateable);
	void RunUpdates();
}



internal class UpdateTimer(
	IOptions<UpdateLoopOptions> updateTimerOptions,
	Time time,
	UpdateableLogger updateableLogger
) : IUpdateTimer
{
	private readonly List<IUpdateable> _updateables = [];
	private readonly Lock _tickLock = new();

	private readonly TickTimeCalculator _tickTimeCalculator =
		updateTimerOptions.Value.FixedTimeStep == null
			? new DynamicTickTimeCalculator()
			: new FixedTickTimeCalculator(
				updateTimerOptions.Value.FixedTimeStep.Value,
				updateTimerOptions.Value.ForceOneUpdatePerDraw
			);

	public bool IsStopped { get; set; }


	public void Add(IUpdateable updateable)
	{
		_updateables.Add(updateable);
	}


	public void RunUpdates()
	{
		lock (_tickLock)
		{
			var tickTiming = _tickTimeCalculator.CalculateTickTiming();
			for (int i = 0; i < tickTiming.UpdateCount && !IsStopped; i++)
			{
				time.UpdateTime(tickTiming.ElapsedTimePerUpdate);

				updateableLogger.StartNewSet();
				foreach (var updatable in _updateables)
				{
					updateableLogger.StartMeasurement(updatable);
					updatable.Update();
					updateableLogger.FinishMeasurement();
				}

				updateableLogger.LogSetResults();
			}

			time.UpdateDrawTime(tickTiming.TotalElapsedTime);
		}
	}



	private readonly struct TickTiming(
		TimeSpan elapsedTimePerUpdate,
		int updateCount
	)
	{
		public readonly TimeSpan ElapsedTimePerUpdate = elapsedTimePerUpdate;
		public readonly int UpdateCount = updateCount;
		public TimeSpan TotalElapsedTime => ElapsedTimePerUpdate * UpdateCount;
	}



	private abstract class TickTimeCalculator
	{
		private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
		private TimeSpan _lastTickTime;
		private readonly TimeSpan _maximumElapsedTime = TimeSpan.FromMilliseconds(500.0);

		public abstract TickTiming CalculateTickTiming();


		protected TimeSpan GetElapsedAdjustedTime()
		{
			var totalRawTicks = _stopwatch.Elapsed;
			var tickTime = totalRawTicks - _lastTickTime;
			_lastTickTime = totalRawTicks;

			return
				tickTime > _maximumElapsedTime
					? _maximumElapsedTime
					: tickTime;
		}
	}



	private class DynamicTickTimeCalculator : TickTimeCalculator
	{
		public override TickTiming CalculateTickTiming() =>
			new(GetElapsedAdjustedTime(), 1);
	}



	private class FixedTickTimeCalculator(
		TimeSpan fixedTimeStep,
		bool forceOneUpdatePerDraw
	) : TickTimeCalculator
	{
		/// <summary>For carrying over small remainders of time to the next tick.</summary>
		private TimeSpan _accumulatedElapsedGameTime;


		public override TickTiming CalculateTickTiming()
		{
			var elapsedAdjustedTime = GetElapsedAdjustedTime();

			if (
				Math.Abs(elapsedAdjustedTime.Ticks - fixedTimeStep.Ticks)
				< (fixedTimeStep.Ticks >> 6)
			)
			{
				elapsedAdjustedTime = fixedTimeStep;
			}

			_accumulatedElapsedGameTime += elapsedAdjustedTime;

			var updateCount =
				forceOneUpdatePerDraw
					? 1
					: (int)(_accumulatedElapsedGameTime / fixedTimeStep);

			if (updateCount == 0)
			{
				return new TickTiming(TimeSpan.Zero, 0);
			}

			_accumulatedElapsedGameTime -= (updateCount * fixedTimeStep);

			return new TickTiming(fixedTimeStep, updateCount);
		}
	}
}

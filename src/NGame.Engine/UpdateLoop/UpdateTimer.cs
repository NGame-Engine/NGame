using NGame.Engine;

namespace NGame.UpdateLoop;



public interface IUpdateTimer
{
	bool IsStopped { get; set; }
	void Add(IUpdateable updateable);
	void RunUpdates();
}



internal class UpdateTimer(
	TickTimeCalculator tickTimeCalculator,
	Time time,
	UpdateableLogger updateableLogger
) : IUpdateTimer
{
	private readonly List<IUpdateable> _updateables = [];
	private readonly Lock _tickLock = new();


	public bool IsStopped { get; set; }


	public void Add(IUpdateable updateable)
	{
		lock (_tickLock)
		{
			_updateables.Add(updateable);
		}
	}


	public void RunUpdates()
	{
		lock (_tickLock)
		{
			var tickTiming = tickTimeCalculator.CalculateTickTiming();
			var factor = time.Factor;
			for (int i = 0; i < tickTiming.UpdateCount && !IsStopped; i++)
			{
				time.UpdateTime(tickTiming.ElapsedTimePerUpdate, factor);

				updateableLogger.StartNewSet();
				foreach (var updatable in _updateables)
				{
					updateableLogger.StartMeasurement(updatable);
					updatable.Update();
					updateableLogger.FinishMeasurement();
				}

				updateableLogger.LogSetResults();
			}
		}
	}
}

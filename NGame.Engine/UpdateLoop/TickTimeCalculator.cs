namespace NGame.UpdateLoop;



internal abstract class TickTimeCalculator(TimeProvider timeProvider)
{
	private long _lastTimestamp = timeProvider.GetTimestamp();
	private readonly TimeSpan _maximumElapsedTime = TimeSpan.FromMilliseconds(500.0);

	public abstract TickTiming CalculateTickTiming();


	protected TimeSpan GetElapsedAdjustedTime()
	{
		var currentTimestamp = timeProvider.GetTimestamp();
		var tickTime = timeProvider.GetElapsedTime(_lastTimestamp, currentTimestamp);
		_lastTimestamp = currentTimestamp;

		return
			tickTime > _maximumElapsedTime
				? _maximumElapsedTime
				: tickTime;
	}
}



internal readonly struct TickTiming(
	TimeSpan elapsedTimePerUpdate,
	int updateCount
)
{
	public readonly TimeSpan ElapsedTimePerUpdate = elapsedTimePerUpdate;
	public readonly int UpdateCount = updateCount;
}



internal class DynamicTickTimeCalculator(TimeProvider timeProvider)
	: TickTimeCalculator(timeProvider)
{
	public override TickTiming CalculateTickTiming() =>
		new(GetElapsedAdjustedTime(), 1);
}



internal class FixedTickTimeCalculator(
	TimeSpan fixedTimeStep,
	bool forceOneUpdatePerDraw,
	int maxUpdatesPerCall,
	TimeProvider timeProvider
) : TickTimeCalculator(timeProvider)
{
	/// <summary>For carrying over small remainders of time to the next tick.</summary>
	private TimeSpan _accumulatedElapsedGameTime;


	public override TickTiming CalculateTickTiming()
	{
		var elapsedAdjustedTime = GetElapsedAdjustedTime();
		_accumulatedElapsedGameTime += elapsedAdjustedTime;

		var updateCount =
			forceOneUpdatePerDraw
				? 1
				: (int)(_accumulatedElapsedGameTime / fixedTimeStep);

		updateCount = Math.Min(updateCount, maxUpdatesPerCall);

		if (updateCount == 0)
		{
			return new TickTiming(TimeSpan.Zero, 0);
		}

		_accumulatedElapsedGameTime -= (updateCount * fixedTimeStep);

		return new TickTiming(fixedTimeStep, updateCount);
	}
}

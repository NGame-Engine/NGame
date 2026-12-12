using Microsoft.Extensions.Options;
using NGame.Engine;

namespace NGame.UpdateLoop;



internal class TickTimeCalculatorFactory(
	IOptions<UpdateLoopOptions> updateTimerOptions,
	TimeProvider timeProvider
) : IFactory<TickTimeCalculator>
{
	public TickTimeCalculator Create()
	{
		var updateLoopOptions = updateTimerOptions.Value;

		if (updateLoopOptions.FixedTimeStep == null)
		{
			return new DynamicTickTimeCalculator(timeProvider);
		}


		var fixedTimeStep = updateLoopOptions.FixedTimeStep.Value;
		if (fixedTimeStep <= TimeSpan.Zero)
		{
			throw new InvalidOperationException(
				$"Fixed timestep needs to be positive (is {fixedTimeStep})");
		}

		var maxUpdatesPerCall = updateLoopOptions.MaxUpdatesPerCall;
		if (maxUpdatesPerCall < 1)
		{
			throw new InvalidOperationException(
				$"MaxUpdatesPerCall needs to be >= 1 (is {maxUpdatesPerCall})");
		}

		return new FixedTickTimeCalculator(
			fixedTimeStep,
			updateLoopOptions.ForceOneUpdatePerDraw,
			maxUpdatesPerCall,
			timeProvider
		);
	}
}

using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Standard.Tests.Engine.UpdateLoop;



public class TimeTests
{
	[Fact]
	public void Factor_ClampsNegativeValuesToZero()
	{
		var time = new Time { Factor = -1 };

		time.Factor.Should().Be(0);
	}


	[Fact]
	public void UpdateTime_AppliesFactorToDeltaAndAccumulates()
	{
		var time = new Time { Factor = 2 };

		time.UpdateTime(TimeSpan.FromMilliseconds(10), time.Factor);

		time.UpdateDelta.Should().Be(TimeSpan.FromMilliseconds(20));
		time.TotalTime.Should().Be(TimeSpan.FromMilliseconds(20));
		time.UpdateDeltaUnscaled.Should().Be(TimeSpan.FromMilliseconds(10));
		time.TotalTimeUnscaled.Should().Be(TimeSpan.FromMilliseconds(10));
		time.UpdateCount.Should().Be(1);
	}
}

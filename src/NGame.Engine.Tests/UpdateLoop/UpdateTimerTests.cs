using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NGame.UpdateLoop;

namespace NGame.Engine.Tests.UpdateLoop;

public class UpdateTimerTests
{
	private static UpdateTimer CreateUpdateTimer(
		UpdateLoopOptions options,
		FakeTimeProvider? timeProvider = null
	)
	{
		var time = new Time();
		var updateableLogger = new UpdateableLogger(new NullLogger<UpdateableLogger>());
		timeProvider ??= new FakeTimeProvider();

		var tickTimeCalculator = new TickTimeCalculatorFactory(
			Options.Create(options),
			timeProvider
		).Create();

		return new UpdateTimer(
			tickTimeCalculator,
			time,
			updateableLogger
		);
	}


	[Fact]
	public void DynamicTimeStep_SingleUpdate_UpdatesOnce()
	{
		// Arrange
		var options = new UpdateLoopOptions();
		var timeProvider = new FakeTimeProvider();
		var updateTimer = CreateUpdateTimer(options, timeProvider);
		var counter = 0;
		updateTimer.Add(new DelegateUpdateable(() => counter++));

		// Act
		timeProvider.Advance(TimeSpan.FromMilliseconds(16));
		updateTimer.RunUpdates();

		// Assert
		counter.Should().Be(1);
	}


	[Fact]
	public void FixedTimeStep_AccumulatesTime_RunsMultipleUpdates()
	{
		// Arrange
		var options = new UpdateLoopOptions
		{
			FixedTimeStep = TimeSpan.FromMilliseconds(10),
			MaxUpdatesPerCall = 10,
		};
		var timeProvider = new FakeTimeProvider();
		var updateTimer = CreateUpdateTimer(options, timeProvider);
		var counter = 0;
		updateTimer.Add(new DelegateUpdateable(() => counter++));

		// Act
		timeProvider.Advance(TimeSpan.FromMilliseconds(35));
		updateTimer.RunUpdates();

		// Assert
		counter.Should().Be(3);
	}


	[Fact]
	public void FixedTimeStep_DoesNotExceedMaxUpdatesPerCall()
	{
		// Arrange
		var options = new UpdateLoopOptions
		{
			FixedTimeStep = TimeSpan.FromMilliseconds(10),
			MaxUpdatesPerCall = 2,
		};
		var timeProvider = new FakeTimeProvider();
		var updateTimer = CreateUpdateTimer(options, timeProvider);
		var counter = 0;
		updateTimer.Add(new DelegateUpdateable(() => counter++));

		// Act
		timeProvider.Advance(TimeSpan.FromMilliseconds(100));
		updateTimer.RunUpdates();

		// Assert
		counter.Should().Be(2);
	}


	[Fact]
	public void FixedTimeStep_RemainderCarriedOver()
	{
		// Arrange
		var options = new UpdateLoopOptions
		{
			FixedTimeStep = TimeSpan.FromMilliseconds(10),
			MaxUpdatesPerCall = 10,
		};
		var timeProvider = new FakeTimeProvider();
		var updateTimer = CreateUpdateTimer(options, timeProvider);
		var counter = 0;
		updateTimer.Add(new DelegateUpdateable(() => counter++));

		// Act
		timeProvider.Advance(TimeSpan.FromMilliseconds(25));
		updateTimer.RunUpdates();
		timeProvider.Advance(TimeSpan.FromMilliseconds(5));
		updateTimer.RunUpdates();

		// Assert
		counter.Should().Be(3);
	}


	[Fact]
	public void FixedTimeStep_ForceOneUpdatePerDraw_RunsOncePerCall()
	{
		// Arrange
		var options = new UpdateLoopOptions
		{
			FixedTimeStep = TimeSpan.FromMilliseconds(10),
			ForceOneUpdatePerDraw = true,
			MaxUpdatesPerCall = 10,
		};
		var timeProvider = new FakeTimeProvider();
		var updateTimer = CreateUpdateTimer(options, timeProvider);
		var counter = 0;
		updateTimer.Add(new DelegateUpdateable(() => counter++));

		// Act
		timeProvider.Advance(TimeSpan.FromMilliseconds(100));
		updateTimer.RunUpdates();

		// Assert
		counter.Should().Be(1);
	}


	[Fact]
	public void IsStopped_StopsUpdateLoop()
	{
		// Arrange
		var options = new UpdateLoopOptions
		{
			FixedTimeStep = TimeSpan.FromMilliseconds(10),
			MaxUpdatesPerCall = 10,
		};
		var timeProvider = new FakeTimeProvider();
		var updateTimer = CreateUpdateTimer(options, timeProvider);
		var counter = 0;
		updateTimer.Add(new DelegateUpdateable(() =>
		{
			counter++;
			updateTimer.IsStopped = true;
		}))
		;

		// Act
		timeProvider.Advance(TimeSpan.FromMilliseconds(100));
		updateTimer.RunUpdates();

		// Assert
		counter.Should().Be(1);
	}



	[Fact]
	public void FixedTimeStep_ZeroOrNegative_Throws()
	{
		// Arrange
		var options = new UpdateLoopOptions
		{
			FixedTimeStep = TimeSpan.Zero,
		};
		var factory = new TickTimeCalculatorFactory(
			Options.Create(options),
			new FakeTimeProvider()
		);

		// Act
		var act = factory.Create;

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void MaxUpdatesPerCall_LessThanOne_Throws()
	{
		// Arrange
		var options = new UpdateLoopOptions
		{
			FixedTimeStep = TimeSpan.FromMilliseconds(10),
			MaxUpdatesPerCall = 0,
		};
		var factory = new TickTimeCalculatorFactory(
			Options.Create(options),
			new FakeTimeProvider()
		);

		// Act
		var act = factory.Create;

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}



	private sealed class FakeTimeProvider : TimeProvider
	{
		private long _timestamp = 1_000_000;

		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		public override DateTimeOffset GetUtcNow() =>
			DateTimeOffset.UtcNow;


		public override long GetTimestamp() => _timestamp;


		public void Advance(TimeSpan time)
		{
			_timestamp += time.Ticks;
		}
	}



	private sealed class DelegateUpdateable(Action action) : IUpdateable
	{
		public void Update() => action();
	}



	private sealed class NullLogger<T> : ILogger<T>
	{
		public IDisposable? BeginScope<TState>(TState state)
			where TState : notnull => null;

		public bool IsEnabled(LogLevel logLevel) => false;

		public void Log<TState>(
			LogLevel logLevel,
			EventId eventId,
			TState state,
			Exception? exception,
			Func<TState, Exception?, string> formatter
		)
		{
		}
	}
}

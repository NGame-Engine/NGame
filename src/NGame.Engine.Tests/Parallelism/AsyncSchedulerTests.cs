using AwesomeAssertions;
using NGame.Parallelism;

namespace NGame.Engine.Tests.Parallelism;



public class AsyncSchedulerTests
{
	[Fact]
	public async Task WaitNextFrame_ResumesOnNextUpdate()
	{
		// Arrange
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(),
			new ContinuationQueue(time));

		bool continued = false;


		// Act
		var task = RunAsync();


		// Assert
		task.IsCompleted.Should().BeFalse();

		scheduler.Update();
		await task;

		continued.Should().BeTrue();
		return;

		async Task RunAsync()
		{
			await scheduler.WaitNextFrame();
			continued = true;
		}
	}


	[Fact]
	public async Task WaitSimulated_WaitsForSimulatedTime()
	{
		// Arrange
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(),
			new ContinuationQueue(time));


		// Act
		var task = RunAsync();


		// Assert
		time.UpdateTime(TimeSpan.FromSeconds(0.5), 1.0);
		scheduler.Update();
		task.IsCompleted.Should().BeFalse();

		time.UpdateTime(TimeSpan.FromSeconds(0.6), 1.0);
		scheduler.Update();
		await task;
		return;

		async Task RunAsync()
		{
			await scheduler.WaitSimulated(TimeSpan.FromSeconds(1.0));
		}
	}


	[Fact]
	public async Task WaitRealtime_WaitsForRealTime()
	{
		// Arrange
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(),
			new ContinuationQueue(time));


		// Act
		var task = RunAsync();


		// Assert
		time.UpdateTime(TimeSpan.FromSeconds(0.5), 2.0);
		scheduler.Update();
		task.IsCompleted.Should().BeFalse();

		time.UpdateTime(TimeSpan.FromSeconds(0.6), 2.0);
		scheduler.Update();
		await task;
		return;

		async Task RunAsync()
		{
			await scheduler.WaitRealtime(TimeSpan.FromSeconds(1.0));
		}
	}


	[Fact]
	public async Task WaitSimulated_RespectsTimeFactor()
	{
		// Arrange
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(),
			new ContinuationQueue(time));


		// Act
		var task = RunAsync();


		// Assert
		time.UpdateTime(TimeSpan.FromSeconds(0.4), 2.0);
		scheduler.Update();
		task.IsCompleted.Should().BeFalse();

		time.UpdateTime(TimeSpan.FromSeconds(0.2), 2.0);
		scheduler.Update();
		await task;
		return;

		async Task RunAsync()
		{
			await scheduler.WaitSimulated(TimeSpan.FromSeconds(1.0));
		}
	}


	[Fact]
	public async Task RunOnThread_RunsOnBackgroundThreadAndResumesOnUpdateLoop()
	{
		// Arrange
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(),
			new ContinuationQueue(time));

		async Task<int> RunAsync() =>
			await scheduler.RunOnThread(() => 42);


		// Act
		var task = RunAsync();

		while (!task.IsCompleted)
		{
			scheduler.Update();
			await Task.Yield();
		}

		var result = await task;


		// Assert
		result.Should().Be(42);
	}


	[Fact]
	public async Task RunOnThread_PropagatesExceptions()
	{
		// Arrange
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(),
			new ContinuationQueue(time));

		async Task RunAsync() =>
			await scheduler.RunOnThread(new Func<int>(() =>
				throw new InvalidOperationException("boom")));


		// Act
		var task = RunAsync();

		while (!task.IsCompleted)
		{
			scheduler.Update();
			await Task.Yield();
		}

		var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => task);


		// Assert
		exception.Message.Should().Be("boom");
	}


	[Fact]
	public async Task RunOnThread_CancellationTokenIsPassedToWork()
	{
		// Arrange
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(),
			new ContinuationQueue(time));
		var cts = new CancellationTokenSource();

		async Task<int> RunAsync() =>
			await scheduler.RunOnThread(ct =>
			{
				ct.IsCancellationRequested.Should().BeFalse();
				return 42;
			}, cts.Token);


		// Act
		var task = RunAsync();

		while (!task.IsCompleted)
		{
			scheduler.Update();
			await Task.Yield();
		}

		var result = await task;


		// Assert
		result.Should().Be(42);
	}
}

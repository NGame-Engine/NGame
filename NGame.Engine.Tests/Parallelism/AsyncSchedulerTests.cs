using NGame.Parallelism;
using NGame.UpdateLoop;

namespace NGame.Engine.Tests.Parallelism;


public class AsyncSchedulerTests
{
	[Fact]
	public async Task WaitNextFrame_ResumesOnNextUpdate()
	{
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(), new ContinuationQueue(time));

		bool continued = false;
		var task = RunAsync();

		Assert.False(task.IsCompleted);

		scheduler.Update();
		await task;

		Assert.True(continued);

		async Task RunAsync()
		{
			await scheduler.WaitNextFrame();
			continued = true;
		}
	}


	[Fact]
	public async Task WaitSimulated_WaitsForSimulatedTime()
	{
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(), new ContinuationQueue(time));

		var task = RunAsync();

		time.UpdateTime(TimeSpan.FromSeconds(0.5), 1.0);
		scheduler.Update();
		Assert.False(task.IsCompleted);

		time.UpdateTime(TimeSpan.FromSeconds(0.6), 1.0);
		scheduler.Update();
		await task;

		async Task RunAsync()
		{
			await scheduler.WaitSimulated(TimeSpan.FromSeconds(1.0));
		}
	}


	[Fact]
	public async Task WaitRealtime_WaitsForRealTime()
	{
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(), new ContinuationQueue(time));

		var task = RunAsync();

		time.UpdateTime(TimeSpan.FromSeconds(0.5), 2.0);
		scheduler.Update();
		Assert.False(task.IsCompleted);

		time.UpdateTime(TimeSpan.FromSeconds(0.6), 2.0);
		scheduler.Update();
		await task;

		async Task RunAsync()
		{
			await scheduler.WaitRealtime(TimeSpan.FromSeconds(1.0));
		}
	}


	[Fact]
	public async Task WaitSimulated_RespectsTimeFactor()
	{
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(), new ContinuationQueue(time));

		var task = RunAsync();

		time.UpdateTime(TimeSpan.FromSeconds(0.4), 2.0);
		scheduler.Update();
		Assert.False(task.IsCompleted);

		time.UpdateTime(TimeSpan.FromSeconds(0.2), 2.0);
		scheduler.Update();
		await task;

		async Task RunAsync()
		{
			await scheduler.WaitSimulated(TimeSpan.FromSeconds(1.0));
		}
	}


	[Fact]
	public async Task RunOnThread_RunsOnBackgroundThreadAndResumesOnUpdateLoop()
	{
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(), new ContinuationQueue(time));

		async Task<int> RunAsync() =>
			await scheduler.RunOnThread(() => 42);

		var task = RunAsync();

		while (!task.IsCompleted)
		{
			scheduler.Update();
			await Task.Yield();
		}

		var result = await task;

		Assert.Equal(42, result);
	}


	[Fact]
	public async Task RunOnThread_PropagatesExceptions()
	{
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(), new ContinuationQueue(time));

		async Task RunAsync() =>
			await scheduler.RunOnThread<int>(new Func<int>(() => throw new InvalidOperationException("boom")));

		var task = RunAsync();

		while (!task.IsCompleted)
		{
			scheduler.Update();
			await Task.Yield();
		}

		var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => task);

		Assert.Equal("boom", exception.Message);
	}


	[Fact]
	public async Task RunOnThread_CancellationTokenIsPassedToWork()
	{
		var time = new Time();
		var scheduler = new AsyncScheduler(time, new UpdateLoopSynchronizationContext(), new ContinuationQueue(time));
		var cts = new CancellationTokenSource();

		async Task<int> RunAsync() =>
			await scheduler.RunOnThread((CancellationToken ct) =>
			{
				Assert.False(ct.IsCancellationRequested);
				return 42;
			}, cts.Token);

		var task = RunAsync();

		while (!task.IsCompleted)
		{
			scheduler.Update();
			await Task.Yield();
		}

		var result = await task;

		Assert.Equal(42, result);
	}
}

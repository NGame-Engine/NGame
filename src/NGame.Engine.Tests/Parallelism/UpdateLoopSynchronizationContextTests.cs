using System;
using NGame.Parallelism;
using NGame.UpdateLoop;

namespace NGame.Engine.Tests.Parallelism;


	public class UpdateLoopSynchronizationContextTests
	{
		[Fact]
		public void Update_DrainsPostedCallbacks()
		{
			var context = new UpdateLoopSynchronizationContext();
			SynchronizationContext.SetSynchronizationContext(context);

			bool called = false;
			context.Post(_ => called = true, null);

			context.Update();

			Assert.True(called);
		}


		[Fact]
		public void Progress_ReportIsMarshalledToUpdateLoop()
		{
			var context = new UpdateLoopSynchronizationContext();
			SynchronizationContext.SetSynchronizationContext(context);

			var progress = new Progress<int>();
			var reportedValue = -1;
			progress.ProgressChanged += (_, value) => reportedValue = value;

#pragma warning disable xUnit1031 // Intentionally blocking; custom SynchronizationContext must not be captured by the test method.
			Task.Run(() => ((IProgress<int>)progress).Report(42)).GetAwaiter().GetResult();
#pragma warning restore xUnit1031

			context.Update();

			Assert.Equal(42, reportedValue);
		}
	}

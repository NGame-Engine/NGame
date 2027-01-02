using AwesomeAssertions;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Widgets.Progress.SummaryView;

namespace NGame.Editor.App.Tests.Widgets;



public class ProgressSummaryTests
{
	[Fact]
	public void BecomesVisibleWhileAProcessRuns()
	{
		var previousContext = SynchronizationContext.Current;
		SynchronizationContext.SetSynchronizationContext(new InlineSynchronizationContext());
		try
		{
			var service = new EditorProcessService();
			var viewModel = new ProgressSummaryViewModelFactory(service).Create();
			var changedProperties = new List<string?>();
			viewModel.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

			viewModel.IsVisible.Should().BeFalse();

			using var process = service.ShowProcess("Building the solution...");

			viewModel.IsVisible.Should().BeTrue();
			viewModel.Title.Should().Be("Building the solution...");
			changedProperties.Should().Contain(nameof(ProgressSummaryViewModel.IsVisible));
			changedProperties.Should().Contain(nameof(ProgressSummaryViewModel.Title));
		}
		finally
		{
			SynchronizationContext.SetSynchronizationContext(previousContext);
		}
	}



	private sealed class InlineSynchronizationContext : SynchronizationContext
	{
		public override void Post(SendOrPostCallback d, object? state) => d(state);
	}
}

using AwesomeAssertions;

namespace NGame.Platform.Desktop.Graphics.Rendering;



public class RenderListTests
{
	[Fact]
	public void SortAndGroup_OrdersByLayerDepthPipelineBatchAndSequence()
	{
		var list = new RenderList(2);

		list.BeginPipeline(1);
		list.Add(1, 0f, 5u, 1);
		list.BeginPipeline(0);
		list.Add(1, 10f, 2u, 2);
		list.Add(0, -10f, 9u, 3);
		list.Add(0, 5f, 3u, 4);
		list.Add(0, 5f, 1u, 5);
		list.Add(0, 5f, 1u, 6);

		// Act
		list.SortAndGroup();

		// Assert
		list.Items
			.ToArray()
			.Select(x => x.PayloadIndex)
			.Should()
			.Equal(5, 6, 4, 3, 2, 1);
	}


	[Fact]
	public void SortAndGroup_BuildsContiguousRunsPerPipeline()
	{
		var list = new RenderList(2);

		list.BeginPipeline(0);
		list.Add(0, 2f, 0u, 1);
		list.BeginPipeline(1);
		list.Add(0, 0f, 0u, 2);
		list.Add(0, 1f, 0u, 3);
		list.BeginPipeline(0);
		list.Add(0, -2f, 0u, 4);

		// Act
		list.SortAndGroup();

		// Assert
		list.Items.ToArray().Select(x => x.PayloadIndex).Should().Equal(1, 3, 2, 4);
		list.Runs
			.ToArray()
			.Should()
			.Equal(
				new RenderRun(0, 0, 1),
				new RenderRun(1, 1, 2),
				new RenderRun(0, 3, 1)
			);
	}


	[Fact]
	public void GetPipelineItems_ReturnsPipelineItemsInSortedOrder()
	{
		var list = new RenderList(2);

		list.BeginPipeline(0);
		list.Add(0, 1f, 0u, 10);
		list.Add(0, -1f, 0u, 11);
		list.BeginPipeline(1);
		list.Add(0, 0f, 0u, 20);
		list.BeginPipeline(0);
		list.Add(0, 0f, 0u, 12);

		// Act
		list.SortAndGroup();

		// Assert
		list.GetPipelineItems(0)
			.ToArray()
			.Select(x => x.PayloadIndex)
			.Should()
			.Equal(10, 12, 11);
		list.GetPipelineItems(1)
			.ToArray()
			.Select(x => x.PayloadIndex)
			.Should()
			.Equal(20);
	}


	[Fact]
	public void BeginFrame_ClearsItemsAndRuns()
	{
		var list = new RenderList(2);
		list.BeginPipeline(0);
		list.Add(0, 0f, 0u, 1);
		list.SortAndGroup();

		// Act
		list.BeginFrame();

		// Assert
		list.Items.Length.Should().Be(0);
		list.Runs.Length.Should().Be(0);
	}
}

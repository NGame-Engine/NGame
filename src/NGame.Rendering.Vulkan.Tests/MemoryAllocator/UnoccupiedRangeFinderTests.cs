using AwesomeAssertions;
using NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;

namespace NGame.Rendering.Vulkan.Tests.MemoryAllocator;



public class UnoccupiedRangeFinderTests
{
	[Fact]
	public void Find_AllFree_ReturnsFirstSpot()
	{
		// Arrange
		var reservedSpaces = Array.Empty<BufferRange>();


		// Act
		var firstFittingSpot =
			UnoccupiedRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				x => x.Offset,
				x => x.Size,
				50,
				0,
				500
			);


		// Assert
		firstFittingSpot.Should().Be(0ul);
	}


	[Fact]
	public void Find_SpaceInBetween_ReturnsSpaceInBetween()
	{
		// Arrange
		var reservedSpaces = new List<BufferRange>
		{
			new(null!, 0, 0, 100),
			new(null!, 200, 200, 100)
		};


		// Act
		var firstFittingSpot =
			UnoccupiedRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				x => x.Offset,
				x => x.Size,
				50,
				0,
				500
			);


		// Assert
		firstFittingSpot.Should().Be(100);
	}


	[Fact]
	public void Find_SpaceAtTheEnd_ReturnsSpaceAtTheEnd()
	{
		// Arrange
		var reservedSpaces = new List<BufferRange>
		{
			new(null!, 0, 0, 100),
			new(null!, 100, 100, 100)
		};


		// Act
		var firstFittingSpot =
			UnoccupiedRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				x => x.Offset,
				x => x.Size,
				50,
				0,
				500
			);


		// Assert
		firstFittingSpot.Should().Be(200);
	}


	[Fact]
	public void Find_NoFittingSpace_ReturnsNull()
	{
		// Arrange
		var reservedSpaces = new List<BufferRange>
		{
			new(null!, 0, 0, 100),
			new(null!, 140, 140, 100)
		};


		// Act
		var firstFittingSpot =
			UnoccupiedRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				x => x.Offset,
				x => x.Size,
				50,
				0,
				250
			);


		// Assert
		firstFittingSpot.Should().Be(null);
	}


	[Fact]
	public void Find_SpaceInBetween_ReturnsAlignedSpace()
	{
		// Arrange
		var reservedSpaces = new List<BufferRange>
		{
			new(null!, 0, 0, 100),
			new(null!, 200, 200, 100)
		};


		// Act
		var firstFittingSpot =
			UnoccupiedRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				x => x.Offset,
				x => x.Size,
				50,
				11,
				500
			);


		// Assert
		firstFittingSpot.Should().Be(110);
	}


	[Fact]
	public void Find_SpaceInBetweenButNotIfAligned_ReturnsNull()
	{
		// Arrange
		var reservedSpaces = new List<BufferRange>
		{
			new(null!, 0, 0, 100),
			new(null!, 200, 200, 100)
		};


		// Act
		var firstFittingSpot =
			UnoccupiedRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				x => x.Offset,
				x => x.Size,
				95,
				11,
				400
			);


		// Assert
		firstFittingSpot.Should().Be(null);
	}


	[Fact]
	public void Find_AlignedPositionGreaterThanNextOffset_ReturnsNull()
	{
		// Arrange
		var reservedSpaces = new List<BufferRange>
		{
			new(null!, 50, 0, 100),
			new(null!, 170, 170, 100)
		};


		// Act
		var firstFittingSpot =
			UnoccupiedRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				x => x.Offset,
				x => x.Size,
				100,
				100,
				300
			);


		// Assert
		firstFittingSpot.Should().Be(null);
	}
}


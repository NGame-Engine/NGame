using AwesomeAssertions;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;

namespace NGame.Rendering.Vulkan.Tests.MemoryAllocator;



public class MemoryRangeFinderTests
{
	[Theory]
	[InlineData(50UL, 0UL)]
	[InlineData(110UL, null)]
	public void Find_AllFree(ulong neededSize, ulong? expectedIndex)
	{
		// Arrange
		var memoryRangeFinder = new MemoryRangeFinder(1UL);
		var reservedSpaces = Array.Empty<DeviceMemorySpot>();


		// Act
		var firstFittingSpot =
			memoryRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				neededSize,
				ByteSize.Zero,
				100UL,
				true
			);


		// Assert
		firstFittingSpot.Should().Be((ByteSize?)(expectedIndex));
	}


	[Theory]
	[InlineData(50UL, 0UL, 100UL)]
	[InlineData(101UL, 0UL, null)]
	[InlineData(50UL, 11UL, 110UL)]
	[InlineData(91UL, 11UL, null)]
	public void Find_SpaceInBetween(ulong neededSize, ulong alignment, ulong? expectedIndex)
	{
		// Arrange
		var memoryRangeFinder = new MemoryRangeFinder(1UL);
		var reservedSpaces = new List<DeviceMemorySpot>
		{
			new("", null!, 0, 100, MemorySpotType.LinearImage),
			new("", null!, 200, 100, MemorySpotType.LinearImage)
		};

		// Act
		var firstFittingSpot =
			memoryRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				neededSize,
				alignment,
				300,
				true
			);


		// Assert
		firstFittingSpot.Should().Be((ByteSize?)(expectedIndex));
	}


	[Theory]
	[InlineData(50UL, 0UL, 100UL)]
	[InlineData(101UL, 0UL, null)]
	[InlineData(50UL, 11UL, 110UL)]
	[InlineData(91UL, 11UL, null)]
	public void Find_SpaceAtTheEnd(ulong neededSize, ulong alignment, ulong? expectedIndex)
	{
		// Arrange
		var memoryRangeFinder = new MemoryRangeFinder(1UL);
		var reservedSpaces = new List<DeviceMemorySpot>
		{
			new("", null!, 0, 100, MemorySpotType.LinearImage),
		};

		// Act
		var firstFittingSpot =
			memoryRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				neededSize,
				alignment,
				200,
				true
			);


		// Assert
		firstFittingSpot.Should().Be((ByteSize?)(expectedIndex));
	}


	[Theory]
	[InlineData(50UL, 0UL, 100UL)]
	[InlineData(101UL, 0UL, null)]
	[InlineData(50UL, 11UL, 100UL)]
	[InlineData(91UL, 11UL, 100UL)]
	public void Find_BufferImageGranularityAligned(ulong neededSize, ulong alignment, ulong? expectedIndex)
	{
		// Arrange
		var memoryRangeFinder = new MemoryRangeFinder(alignment);
		var reservedSpaces = new List<DeviceMemorySpot>
		{
			new("", null!, 0, 100, MemorySpotType.LinearImage),
			new("", null!, 200, 100, MemorySpotType.LinearImage)
		};


		// Act
		var firstFittingSpot =
			memoryRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				neededSize,
				ByteSize.Zero,
				200,
				true
			);


		// Assert
		firstFittingSpot.Should().Be((ByteSize?)(expectedIndex));
	}


	[Theory]
	[InlineData(50UL, 0UL, 100UL)]
	[InlineData(101UL, 0UL, null)]
	[InlineData(50UL, 11UL, 110UL)]
	[InlineData(91UL, 11UL, null)]
	[InlineData(89UL, 11UL, null)]
	public void Find_BufferImageGranularityUnaligned(ulong neededSize, ulong alignment, ulong? expectedIndex)
	{
		// Arrange
		var memoryRangeFinder = new MemoryRangeFinder(alignment);
		var reservedSpaces = new List<DeviceMemorySpot>
		{
			new("", null!, 0, 100, MemorySpotType.LinearImage),
			new("", null!, 200, 100, MemorySpotType.LinearImage)
		};


		// Act
		var firstFittingSpot =
			memoryRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				neededSize,
				ByteSize.Zero,
				200,
				false
			);


		// Assert
		firstFittingSpot.Should().Be((ByteSize?)(expectedIndex));
	}


	[Theory]
	[InlineData(50UL, 104UL)]
	[InlineData(101UL, null)]
	public void Find_AlignmentAndBufferImageGranularity(ulong neededSize, ulong? expectedIndex)
	{
		// Arrange
		var memoryRangeFinder = new MemoryRangeFinder(8);
		var reservedSpaces = new List<DeviceMemorySpot>
		{
			new("", null!, 0, 100, MemorySpotType.LinearImage),
			new("", null!, 200, 100, MemorySpotType.LinearImage)
		};


		// Act
		var firstFittingSpot =
			memoryRangeFinder.FindUnoccupiedRange(
				reservedSpaces,
				neededSize,
				2,
				200,
				false
			);


		// Assert
		firstFittingSpot.Should().Be((ByteSize?)(expectedIndex));
	}
}


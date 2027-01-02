using NGame.Rendering.Vulkan.Base;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class MemoryRangeFinder(
	ByteSize bufferImageGranularity
)
{
	public ByteSize? FindUnoccupiedRange(
		IEnumerable<DeviceMemorySpot> occupiedRanges,
		ByteSize neededSize,
		ByteSize alignment,
		ByteSize endOfRange,
		bool? isLinearResource
	)
	{
		var currentPosition = ByteSize.Zero;

		foreach (var nextSpot in occupiedRanges.OrderBy(x => x.Offset))
		{
			var needsToAlignByBufferImageGranularity =
				isLinearResource == null ||
				isLinearResource != nextSpot.IsLinearResource;

			var startOfNextSpot =
				needsToAlignByBufferImageGranularity
					? nextSpot.Offset.AlignDown(bufferImageGranularity)
					: nextSpot.Offset;

			if (currentPosition + neededSize < startOfNextSpot)
			{
				return currentPosition;
			}


			currentPosition = nextSpot.End.AlignUp(alignment);

			if (needsToAlignByBufferImageGranularity == false) continue;
			if (bufferImageGranularity == ByteSize.Zero) continue;

			currentPosition = currentPosition.AlignUp(bufferImageGranularity);
		}

		var fitsAtTheEnd = currentPosition + neededSize < endOfRange;
		return fitsAtTheEnd ? currentPosition : null;
	}
}


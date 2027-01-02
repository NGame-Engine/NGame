namespace NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;



public static class UnoccupiedRangeFinder
{
	public static ulong? FindUnoccupiedRange<TOccupied>(
		IEnumerable<TOccupied> occupiedRanges,
		Func<TOccupied, ulong> getOffset,
		Func<TOccupied, ulong> getSize,
		ulong neededSize,
		ulong alignment,
		ulong endOfRange
	)
	{
		var currentPosition = 0UL;

		foreach (var occupiedRange in occupiedRanges.OrderBy(getOffset))
		{
			var alignedPosition =
				alignment == 0 || currentPosition % alignment == 0
					? currentPosition
					: currentPosition + alignment - currentPosition % alignment;

			var fitsAtCurrentPosition =
				alignedPosition < getOffset(occupiedRange) && // prevent underflow error
				getOffset(occupiedRange) - alignedPosition >= neededSize;


			if (fitsAtCurrentPosition) return alignedPosition;

			currentPosition = getOffset(occupiedRange) + getSize(occupiedRange);
		}

		var alignedPositionAtTheEnd =
			alignment == 0 || currentPosition % alignment == 0
				? currentPosition
				: currentPosition + alignment - currentPosition % alignment;


		var fitsAtTheEnd = alignedPositionAtTheEnd + neededSize <= endOfRange;
		return fitsAtTheEnd ? alignedPositionAtTheEnd : null;
	}
}


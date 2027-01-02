using NGame.Rendering.Vulkan.Base;

namespace NGame.Rendering.Vulkan.MemoryAllocations.Budgets;



public class HeapBudgetProperties(ByteSize budget, ByteSize usage)
{
	public ByteSize Budget { get; } = budget;
	public ByteSize Usage { get; } = usage;

	public ByteSize Remaining => Budget - Usage;
}


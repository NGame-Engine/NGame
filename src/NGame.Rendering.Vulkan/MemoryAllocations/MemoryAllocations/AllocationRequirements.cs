using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class AllocationRequirements(
	MemoryRequirements memoryRequirements,
	bool requiresDedicatedAllocation,
	bool prefersDedicatedAllocation
)
{
	public MemoryRequirements MemoryRequirements { get; } = memoryRequirements;
	public bool RequiresDedicatedAllocation { get; } = requiresDedicatedAllocation;
	public bool PrefersDedicatedAllocation { get; } = prefersDedicatedAllocation;
}


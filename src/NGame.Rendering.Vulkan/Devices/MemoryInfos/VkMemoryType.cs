using NGame.Rendering.Vulkan.Base;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices.MemoryInfos;



public class VkMemoryType(
	int index,
	MemoryType memoryType,
	VkMemoryHeap memoryHeap,
	bool isNonCoherent,
	ByteSize minAlignment
)
{
	public int Index { get; } = index;
	public MemoryType MemoryType { get; } = memoryType;
	public VkMemoryHeap MemoryHeap { get; } = memoryHeap;
	public bool IsNonCoherent { get; } = isNonCoherent;
	public ByteSize MinAlignment { get; } = minAlignment;


	public bool HasFlag(MemoryPropertyFlags flags) =>
		MemoryType.PropertyFlags.HasFlag(flags);


	public bool IsAcceptedBy(MemoryRequirements memoryRequirements) =>
		(memoryRequirements.MemoryTypeBits & (1 << Index)) != 0;
}


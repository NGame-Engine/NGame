using NGame.Rendering.Vulkan.Base;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices.MemoryInfos;



public class VkMemoryHeap(
	int index,
	MemoryHeap memoryHeap,
	ByteSize preferredBlockSize
)
{
	public int Index { get; } = index;
	public MemoryHeap MemoryHeap { get; } = memoryHeap;
	public ByteSize PreferredBlockSize { get; } = preferredBlockSize;
}


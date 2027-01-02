namespace NGame.Rendering.Vulkan.Devices.MemoryInfos;



public class DeviceMemoryInfo(
	List<VkMemoryHeap> memoryHeaps,
	List<VkMemoryType> memoryTypes
)
{
	public List<VkMemoryHeap> MemoryHeaps { get; } = memoryHeaps;
	public List<VkMemoryType> MemoryTypes { get; } = memoryTypes;
}


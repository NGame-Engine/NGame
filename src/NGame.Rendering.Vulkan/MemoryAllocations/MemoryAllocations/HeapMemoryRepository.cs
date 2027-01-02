using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using NGame.Rendering.Vulkan.MemoryAllocations.Budgets;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class HeapMemoryRepository(
	List<HeapMemoryAllocator> heapMemoryAllocators
)
{
	public DeviceMemorySpot? CreateDeviceMemorySpot(
		string name,
		VkMemoryType vkMemoryType,
		MemoryRequirements memoryRequirements,
		MemorySpotType memorySpotType
	) =>
		GetAllocatorForType(vkMemoryType)
			.GetDeviceMemorySpot(
				name,
				vkMemoryType,
				memoryRequirements,
				memorySpotType
			);


	public void FreeMemorySpot(DeviceMemorySpot deviceMemorySpot)
	{
		var vkMemoryType = deviceMemorySpot.VkDeviceMemory.VkMemoryType;
		var heapMemoryAllocator = GetAllocatorForType(vkMemoryType);
		heapMemoryAllocator.FreeMemorySpot(deviceMemorySpot);
	}


	public List<HeapBudgetSnapshot> GetHeapBudgetSnapshots() =>
		heapMemoryAllocators
			.Select(x => x.GetHeapBudgetSnapshot())
			.ToList();


	private HeapMemoryAllocator GetAllocatorForType(VkMemoryType vkMemoryType) =>
		heapMemoryAllocators
			.First(x => x.VkMemoryHeap == vkMemoryType.MemoryHeap);
}


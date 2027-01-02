using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;

namespace NGame.Rendering.Vulkan.MemoryAllocations.Budgets;



public record HeapBudgetSnapshot(
	VkMemoryHeap VkMemoryHeap,
	HeapBudgetProperties? HeapBudgetProperties,
	List<DeviceMemorySnapshot> DeviceMemorySnapshots
);



public record DeviceMemorySnapshot(
	VkMemoryType VkMemoryType,
	ByteSize Size,
	List<DeviceMemorySpotSnapshot> SpotSnapshots
);



public record DeviceMemorySpotSnapshot(
	string Name,
	ByteSize Offset,
	ByteSize AllocationSize,
	MemorySpotType MemorySpotType
);


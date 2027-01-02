using Microsoft.Extensions.Logging;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using NGame.Rendering.Vulkan.MemoryAllocations.Budgets;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class HeapMemoryRepositoryFactory(
	ILogger<MemorySpotAllocator> logger,
	Vk vk,
	VkDevice vkDevice,
	VkPhysicalDevice vkPhysicalDevice,
	DeviceMemoryInfo deviceMemoryInfo,
	BudgetExtensionInfoProvider budgetExtensionInfoProvider
)
{
	public HeapMemoryRepository Create()
	{
		var bufferImageGranularity = vkPhysicalDevice.Properties.Limits.BufferImageGranularity;
		var memoryRangeFinder = new MemoryRangeFinder(bufferImageGranularity);

		var heapMemoryAllocators =
			deviceMemoryInfo
				.MemoryHeaps
				.Select(
					x => new HeapMemoryAllocator(
						logger,
						vk,
						vkDevice,
						x,
						budgetExtensionInfoProvider,
						memoryRangeFinder
					)
				)
				.ToList();

		return new HeapMemoryRepository(
			heapMemoryAllocators
		);
	}
}


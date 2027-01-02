using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using NGame.Rendering.Vulkan.Engine;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.Budgets;



public class BudgetExtensionInfoProvider(
	Vk vk,
	VkPhysicalDevice vkPhysicalDevice,
	VulkanOptions vulkanOptions
)
{
	private bool CanUseMemoryBudgetExtension { get; } =
		vulkanOptions.HasExtension("VK_EXT_memory_budget") &&
		vulkanOptions.ApiVersion >= Vk.Version11;


	public unsafe HeapBudgetProperties? GetHeapBudgetProperties(VkMemoryHeap vkMemoryHeap)
	{
		if (CanUseMemoryBudgetExtension == false) return null;

		var budgetProps = GetBudgetProps();

		var budget = budgetProps.HeapBudget[vkMemoryHeap.Index];
		var usage = budgetProps.HeapUsage[vkMemoryHeap.Index];

		var heapSize = vkMemoryHeap.MemoryHeap.Size;
		if (budget == 0UL || budget > heapSize)
		{
			budget = heapSize * 8 / 10; // Try not to fill a heap more than 80%
		}

		return new HeapBudgetProperties(budget, usage);
	}


	private unsafe PhysicalDeviceMemoryBudgetPropertiesEXT GetBudgetProps()
	{
		var budgetProps = new PhysicalDeviceMemoryBudgetPropertiesEXT
		{
			SType = StructureType.PhysicalDeviceMemoryBudgetPropertiesExt
		};
		var memProps = new PhysicalDeviceMemoryProperties2
		{
			SType = StructureType.PhysicalDeviceMemoryProperties2,
			PNext = &budgetProps
		};

		vk.GetPhysicalDeviceMemoryProperties2(vkPhysicalDevice, &memProps);

		return budgetProps;
	}
}

using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.ImageAllocations;



public sealed class ImageExtensionAdapter(
	Vk vk,
	VkDevice vkDevice
)
{
	public unsafe AllocationRequirements GetImageMemoryRequirements(Image image)
	{
		vk.GetImageMemoryRequirements(vkDevice, image, out var memoryRequirements);
		return new AllocationRequirements(memoryRequirements, false, false);
	}
}


using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;



public sealed class BufferExtensionAdapter(
	Vk vk,
	VkDevice vkDevice
)
{
	public BufferUsageFlags GetBufferUsageFlags(BufferCreateInfo bufferCreateInfo) =>
		bufferCreateInfo.Usage;


	public unsafe AllocationRequirements GetBufferMemoryRequirements(Buffer buffer)
	{
		vk.GetBufferMemoryRequirements(vkDevice, buffer, out var memoryRequirements);
		return new AllocationRequirements(memoryRequirements, false, false);
	}
}


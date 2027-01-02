using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.MemoryAllocations.Budgets;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class DeviceMemorySpot(
	string name,
	VkDeviceMemory vkDeviceMemory,
	ByteSize offset,
	ByteSize allocationSize,
	MemorySpotType memorySpotType
)
{
	public string Name { get; } = name;
	public VkDeviceMemory VkDeviceMemory { get; } = vkDeviceMemory;
	public ByteSize Offset { get; } = offset;
	public ByteSize AllocationSize { get; } = allocationSize;
	public MemorySpotType MemorySpotType { get; } = memorySpotType;
	public bool? IsLinearResource => MemorySpotType.IsLinear();
	public ByteSize End => Offset + AllocationSize;


	public DeviceMemorySpotSnapshot GetSnapshot() => new(Name, Offset, AllocationSize, MemorySpotType);


	public nint MapMemory(Vk vk, VkDevice vkDevice) =>
		VkDeviceMemory.MapMemory(vk, vkDevice, this) + (nint)Offset.InByte;


	public void UnmapMemory(Vk vk, VkDevice vkDevice) =>
		VkDeviceMemory.UnmapMemory(vk, vkDevice, this);
}


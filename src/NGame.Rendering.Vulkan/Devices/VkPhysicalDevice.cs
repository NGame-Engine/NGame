using NGame.Rendering.Vulkan.Base;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices;



public class VkPhysicalDevice(
	PhysicalDevice physicalDevice,
	List<QueueFamily> queueFamilies,
	PhysicalDeviceFeatures availableFeatures,
	PhysicalDeviceProperties properties
)
{
	public PhysicalDevice PhysicalDevice { get; } = physicalDevice;
	public List<QueueFamily> QueueFamilies { get; } = queueFamilies;
	public PhysicalDeviceFeatures AvailableFeatures { get; } = availableFeatures;
	public PhysicalDeviceProperties Properties { get; } = properties;


	public static implicit operator PhysicalDevice(VkPhysicalDevice vkPhysicalDevice) =>
		vkPhysicalDevice.PhysicalDevice;
}


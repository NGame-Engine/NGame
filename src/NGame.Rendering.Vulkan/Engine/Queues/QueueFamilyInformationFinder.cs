using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace NGame.Rendering.Vulkan.Engine.Queues;



public class QueueFamilyInformationFinder(
	Vk vk,
	KhrSurface khrSurface,
	VkSurfaceKhr vkSurfaceKhr
)
{
	public List<QueueFamily> GetQueueInformations(PhysicalDevice physicalDevice) =>
		GetQueueFamilyPropertiesArray(physicalDevice)
			.Select((properties, index) =>
				CreateQueueInformation(index, properties, physicalDevice)
			)
			.ToList();


	private unsafe QueueFamilyProperties[] GetQueueFamilyPropertiesArray(PhysicalDevice physicalDevice)
	{
		uint queueFamilyCount = 0;
		vk.GetPhysicalDeviceQueueFamilyProperties(
			physicalDevice, ref queueFamilyCount, null);

		var queueFamilies = new QueueFamilyProperties[queueFamilyCount];
		fixed (QueueFamilyProperties* queueFamiliesPtr = queueFamilies)
		{
			vk.GetPhysicalDeviceQueueFamilyProperties(
				physicalDevice, ref queueFamilyCount, queueFamiliesPtr);
		}

		return queueFamilies;
	}


	private QueueFamily CreateQueueInformation(
		int index,
		QueueFamilyProperties properties,
		PhysicalDevice physicalDevice
	)
	{
		khrSurface
			.GetPhysicalDeviceSurfaceSupport(
				physicalDevice,
				(uint)index,
				vkSurfaceKhr,
				out var presentingIsSupported
			)
			.EnsureSuccess();


		return new QueueFamily(
			(uint)index, properties.QueueFlags, presentingIsSupported);
	}
}


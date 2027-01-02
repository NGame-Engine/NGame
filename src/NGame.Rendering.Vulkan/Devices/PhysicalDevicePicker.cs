using NGame.Rendering.Vulkan.Engine.Queues;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices;



public class PhysicalDevicePicker(
	Vk vk,
	VkInstance vkInstance,
	QueueFamilyInformationFinder queueFamilyInformationFinder,
	IDeviceRater deviceRater
)
{
	public VkPhysicalDevice PickPhysicalDevice()
	{
		var physicalDeviceInformation =
			vk
				.GetPhysicalDevices(vkInstance)
				.Select(Create)
				.Select(
					x => new
					{
						PhysicalDeviceInformation = x,
						SuitabilityRating = deviceRater.RatePhysicalDevice(x)
					}
				)
				.Where(x => x.SuitabilityRating != null)
				.OrderByDescending(x => x.SuitabilityRating)
				.Select(x => x.PhysicalDeviceInformation)
				.FirstOrDefault();

		if (
			physicalDeviceInformation == null ||
			physicalDeviceInformation.PhysicalDevice.Handle == 0
		)
		{
			throw new Exception("failed to find a suitable GPU!");
		}


		return physicalDeviceInformation;
	}


	private VkPhysicalDevice Create(PhysicalDevice physicalDevice)
	{
		var queueInformations = queueFamilyInformationFinder
			.GetQueueInformations(physicalDevice);

		vk.GetPhysicalDeviceFeatures(physicalDevice, out PhysicalDeviceFeatures physicalDeviceFeatures);
		vk.GetPhysicalDeviceProperties(physicalDevice, out var physicalDeviceProperties);

		return new VkPhysicalDevice(
			physicalDevice,
			queueInformations,
			physicalDeviceFeatures,
			physicalDeviceProperties
		);
	}
}


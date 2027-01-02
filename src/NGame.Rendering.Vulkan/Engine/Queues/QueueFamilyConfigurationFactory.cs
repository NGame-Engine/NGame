using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Queues;



public class QueueFamilyConfigurationFactory(
	VkPhysicalDevice vkPhysicalDevice
)
{
	public QueueFamilyConfiguration Create()
	{
		var queueInformations = vkPhysicalDevice.QueueFamilies;


		var transferOnlyQueue =
			queueInformations
				.FirstOrDefault(x =>
					x.QueueFlags.HasFlag(QueueFlags.TransferBit) &&
					x.QueueFlags.HasFlag(QueueFlags.GraphicsBit) == false &&
					x.QueueFlags.HasFlag(QueueFlags.ComputeBit) == false
				);

		var graphicsAndPresentQueue =
			queueInformations
				.FirstOrDefault(x =>
					x.QueueFlags.HasFlag(QueueFlags.GraphicsBit) &&
					x.PresentingIsSupported
				);

		if (graphicsAndPresentQueue != null)
		{
			return new QueueFamilyConfiguration(
				graphicsAndPresentQueue.Index,
				null,
				transferOnlyQueue?.Index
			);
		}

		var graphicsQueue = queueInformations.FirstOrDefault(x =>
			x.QueueFlags.HasFlag(QueueFlags.GraphicsBit)
		) ?? throw new InvalidOperationException("No graphics queue available");

		var presentQueue = queueInformations.FirstOrDefault(x =>
			x.PresentingIsSupported
		) ?? throw new InvalidOperationException("No present queue available");

		return new QueueFamilyConfiguration(
			graphicsQueue.Index,
			presentQueue.Index,
			transferOnlyQueue?.Index
		);
	}
}


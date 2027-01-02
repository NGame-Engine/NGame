using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Queues;



public class QueueManagerFactory(
	Vk vk,
	VkDevice vkDevice,
	QueueFamilyConfiguration queueFamilyConfiguration
)
{
	public QueueManager Create()
	{
		var graphicsFamilyIndex = queueFamilyConfiguration.GraphicsFamilyIndex;
		var graphicsQueue = vk.GetDeviceQueue(vkDevice, graphicsFamilyIndex, 0);
		var graphicsQueueWrapper = new VkQueue(graphicsFamilyIndex, graphicsQueue);


		var dedicatedPresentFamilyIndex =
			queueFamilyConfiguration.DedicatedPresentFamilyIndex;
		var presentQueueWrapper =
			dedicatedPresentFamilyIndex == null
				? graphicsQueueWrapper
				: new VkQueue(
					dedicatedPresentFamilyIndex.Value,
					vk.GetDeviceQueue(vkDevice, dedicatedPresentFamilyIndex.Value, 0)
				);


		return new QueueManager(
			graphicsQueueWrapper,
			presentQueueWrapper
		);
	}
}

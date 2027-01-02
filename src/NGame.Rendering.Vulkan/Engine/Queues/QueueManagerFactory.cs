using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Queues;



public class QueueManagerFactory(
	Vk vk,
	VkDevice vkDevice,
	QueueFamilyConfiguration queueFamilyConfiguration
)
{
	public unsafe QueueManager Create()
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


		var dedicatedTransferFamilyIndex =
			queueFamilyConfiguration.DedicatedTransferFamilyIndex;
		var transferQueueWrapper =
			// TODO use transfer queue if present
			dedicatedTransferFamilyIndex == null || true
				? graphicsQueueWrapper
				: new VkQueue(
					dedicatedTransferFamilyIndex.Value,
					vk.GetDeviceQueue(vkDevice, dedicatedTransferFamilyIndex.Value, 0)
				);

		var commandPoolCreateInfo =
			new CommandPoolCreateInfo
			{
				SType = StructureType.CommandPoolCreateInfo,
				QueueFamilyIndex = transferQueueWrapper.FamilyIndex,
				Flags = CommandPoolCreateFlags.ResetCommandBufferBit
			};

		vk.CreateCommandPool(
				vkDevice,
				in commandPoolCreateInfo,
				null,
				out var transferCommandPool
			)
			.EnsureSuccess();

		var commandBufferAllocateInfo =
			new CommandBufferAllocateInfo
			{
				SType = StructureType.CommandBufferAllocateInfo,
				Level = CommandBufferLevel.Primary,
				CommandPool = transferCommandPool,
				CommandBufferCount = 1
			};

		vk.AllocateCommandBuffers(
				vkDevice,
				in commandBufferAllocateInfo,
				out CommandBuffer transferCommandBuffer
			)
			.EnsureSuccess();


		return new QueueManager(
			vk,
			vkDevice,
			graphicsQueueWrapper,
			presentQueueWrapper,
			transferQueueWrapper,
			transferCommandPool,
			transferCommandBuffer
		);
	}
}


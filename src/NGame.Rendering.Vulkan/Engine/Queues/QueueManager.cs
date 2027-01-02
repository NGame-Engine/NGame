using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Queues;



public class QueueManager(
	Vk vk,
	VkDevice vkDevice,
	VkQueue graphicsQueue,
	VkQueue presentQueue,
	VkQueue transferQueue,
	CommandPool transferCommandPool,
	CommandBuffer transferCommandBuffer
) : IDisposable
{
	public VkQueue GraphicsQueue { get; } = graphicsQueue;

	public VkQueue PresentQueue { get; } = presentQueue;

	public VkQueue TransferQueue { get; } = transferQueue;


	public unsafe void SubmitTransferCommands(
		Action<CommandBuffer> action
	)
	{
		var commandBuffer = transferCommandBuffer;


		vk.ResetCommandBuffer(commandBuffer, CommandBufferResetFlags.None);

		var commandBufferBeginInfo =
			new CommandBufferBeginInfo
			{
				SType = StructureType.CommandBufferBeginInfo,
				Flags = CommandBufferUsageFlags.OneTimeSubmitBit
			};

		vk.BeginCommandBuffer(commandBuffer, in commandBufferBeginInfo)
			.EnsureSuccess();

		action.Invoke(commandBuffer);

		vk.EndCommandBuffer(commandBuffer).EnsureSuccess();

		var submitInfo =
			new SubmitInfo
			{
				SType = StructureType.SubmitInfo,
				CommandBufferCount = 1,
				PCommandBuffers = &commandBuffer
			};

		vk.QueueSubmit(
			TransferQueue,
			1,
			in submitInfo,
			default
		);

		vk.QueueWaitIdle(TransferQueue);
	}


	unsafe void IDisposable.Dispose()
	{
		vk.DestroyCommandPool(vkDevice, transferCommandPool, null);
	}
}


using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Queues;



public class QueueManager(
	VkQueue graphicsQueue,
	VkQueue presentQueue
)
{
	public VkQueue GraphicsQueue { get; } = graphicsQueue;

	public VkQueue PresentQueue { get; } = presentQueue;
}

using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Queues;



public class VkQueue(uint familyIndex, Queue queue)
{
	public uint FamilyIndex { get; } = familyIndex;
	public Queue Queue { get; } = queue;


	public static implicit operator Queue(VkQueue vkQueue) => vkQueue.Queue;
}


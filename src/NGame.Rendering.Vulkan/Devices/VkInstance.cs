using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices;



public sealed class VkInstance(Instance instance)
{
	public Instance Instance { get; } = instance;


	public static implicit operator Instance(VkInstance vkInstance) =>
		vkInstance.Instance;
}


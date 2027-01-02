using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Pipelines;



public class VkDescriptorSetLayout(
	DescriptorSetLayoutBinding[] bindings,
	DescriptorSetLayout layout
)
{
	public DescriptorSetLayoutBinding[] Bindings { get; } = bindings;
	public DescriptorSetLayout Layout { get; } = layout;


	public static implicit operator DescriptorSetLayout(VkDescriptorSetLayout layout) =>
		layout.Layout;


	public AllocatedDescriptorSet AllocateDescriptorSet(Vk vk, VkDevice vkDevice)
	{
		var pool = vkDevice.CreateDescriptorPool(vk, Bindings);
		var set = vkDevice.AllocateDescriptorSet(vk, Layout, pool);

		return new AllocatedDescriptorSet(pool, set);
	}


	public unsafe void Destroy(Vk vk, Device device)
	{
		vk.DestroyDescriptorSetLayout(device, Layout, null);
	}
}


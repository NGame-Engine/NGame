using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Base;



public static class DescriptorSetLayoutBindingExtensions
{
	public static bool IsDynamic(this DescriptorSetLayoutBinding binding) =>
		binding.DescriptorType == DescriptorType.UniformBufferDynamic ||
		binding.DescriptorType == DescriptorType.StorageBufferDynamic;
}


using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace NGame.Rendering.Vulkan.Base;



public static class DescriptorSetExtensions
{
	public static unsafe void Update(
		this DescriptorSet descriptorSet,
		Vk vk,
		VkDevice vkDevice,
		DescriptorSetLayoutBinding descriptorSetLayoutBinding,
		Buffer buffer,
		ByteSize range
	)
	{
		var descriptorBufferInfo = new DescriptorBufferInfo
		{
			Buffer = buffer,
			Offset = 0ul,
			Range = range.InByte
		};

		var writeDescriptorSets = new WriteDescriptorSet[]
		{
			new()
			{
				SType = StructureType.WriteDescriptorSet,
				DstSet = descriptorSet,
				DstBinding = descriptorSetLayoutBinding.Binding,
				DstArrayElement = 0u,
				DescriptorType = descriptorSetLayoutBinding.DescriptorType,
				DescriptorCount = 1u,
				PBufferInfo = &descriptorBufferInfo
			}
		};

		vk.UpdateDescriptorSets(
			vkDevice,
			writeDescriptorSets,
			[]
		);
	}


	public static unsafe void BindSampler(
		this DescriptorSet descriptorSet,
		Vk vk,
		VkDevice vkDevice,
		DescriptorSetLayoutBinding descriptorSetLayoutBinding,
		ImageView imageView,
		Sampler sampler,
		uint arrayIndex
	)
	{
		var imageInfo = new DescriptorImageInfo
		{
			ImageLayout = ImageLayout.ShaderReadOnlyOptimal,
			ImageView = imageView,
			Sampler = sampler
		};

		var writeDescriptorSets = new WriteDescriptorSet[]
		{
			new()
			{
				SType = StructureType.WriteDescriptorSet,
				DstSet = descriptorSet,
				DstBinding = descriptorSetLayoutBinding.Binding,
				DstArrayElement = arrayIndex,
				DescriptorType = descriptorSetLayoutBinding.DescriptorType,
				DescriptorCount = 1,
				PImageInfo = &imageInfo
			}
		};

		vk.UpdateDescriptorSets(
			vkDevice,
			writeDescriptorSets,
			[]
		);
	}
}


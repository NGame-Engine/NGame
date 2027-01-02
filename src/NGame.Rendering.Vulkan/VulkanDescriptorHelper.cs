using NGame.Rendering.Vulkan.Base;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace NGame.Rendering.Vulkan;



internal static unsafe class VulkanDescriptorHelper
{
	public static DescriptorSetLayout CreateLayout(
		Vk vk,
		Device device,
		params DescriptorSetLayoutBinding[] bindings
	)
	{
		fixed (DescriptorSetLayoutBinding* bindingsPointer = bindings)
		{
			var createInfo = new DescriptorSetLayoutCreateInfo
			{
				SType = StructureType.DescriptorSetLayoutCreateInfo,
				BindingCount = (uint)bindings.Length,
				PBindings = bindingsPointer
			};

			vk.CreateDescriptorSetLayout(device, in createInfo, null, out var layout)
				.EnsureSuccess();
			return layout;
		}
	}


	public static DescriptorPool CreatePool(
		Vk vk,
		Device device,
		uint maxSets,
		params DescriptorPoolSize[] sizes
	) =>
		CreatePool(
			vk,
			device,
			DescriptorPoolCreateFlags.None,
			maxSets,
			sizes
		);


	public static DescriptorPool CreatePool(
		Vk vk,
		Device device,
		DescriptorPoolCreateFlags flags,
		uint maxSets,
		params DescriptorPoolSize[] sizes
	)
	{
		fixed (DescriptorPoolSize* sizesPointer = sizes)
		{
			var createInfo = new DescriptorPoolCreateInfo
			{
				SType = StructureType.DescriptorPoolCreateInfo,
				Flags = flags,
				MaxSets = maxSets,
				PoolSizeCount = (uint)sizes.Length,
				PPoolSizes = sizesPointer
			};

			vk.CreateDescriptorPool(device, in createInfo, null, out var pool)
				.EnsureSuccess();
			return pool;
		}
	}


	public static DescriptorSet Allocate(
		Vk vk,
		Device device,
		DescriptorPool pool,
		DescriptorSetLayout layout
	)
	{
		var allocateInfo = new DescriptorSetAllocateInfo
		{
			SType = StructureType.DescriptorSetAllocateInfo,
			DescriptorPool = pool,
			DescriptorSetCount = 1,
			PSetLayouts = &layout
		};

		vk.AllocateDescriptorSets(device, in allocateInfo, out var set)
			.EnsureSuccess();
		return set;
	}


	public static void UpdateUniformAndStorage(
		Vk vk,
		Device device,
		DescriptorSet descriptorSet,
		Buffer uniformBuffer,
		ulong uniformRange,
		Buffer storageBuffer,
		ulong storageRange,
		uint uniformBinding = 0,
		uint storageBinding = 1
	)
	{
		var uniformInfo = new DescriptorBufferInfo
		{
			Buffer = uniformBuffer,
			Offset = 0,
			Range = uniformRange
		};
		var storageInfo = new DescriptorBufferInfo
		{
			Buffer = storageBuffer,
			Offset = 0,
			Range = storageRange
		};

		var writes = new WriteDescriptorSet[2];
		writes[0] = new WriteDescriptorSet
		{
			SType = StructureType.WriteDescriptorSet,
			DstSet = descriptorSet,
			DstBinding = uniformBinding,
			DstArrayElement = 0,
			DescriptorCount = 1,
			DescriptorType = DescriptorType.UniformBuffer,
			PBufferInfo = &uniformInfo
		};
		writes[1] = new WriteDescriptorSet
		{
			SType = StructureType.WriteDescriptorSet,
			DstSet = descriptorSet,
			DstBinding = storageBinding,
			DstArrayElement = 0,
			DescriptorCount = 1,
			DescriptorType = DescriptorType.StorageBuffer,
			PBufferInfo = &storageInfo
		};

		fixed (WriteDescriptorSet* writesPointer = writes)
		{
			vk.UpdateDescriptorSets(device, 2, writesPointer, 0, null);
		}
	}


	public static void UpdateCombinedImageSampler(
		Vk vk,
		Device device,
		DescriptorSet descriptorSet,
		ImageView imageView,
		Sampler sampler
	)
	{
		var imageInfo = new DescriptorImageInfo
		{
			ImageLayout = ImageLayout.ShaderReadOnlyOptimal,
			ImageView = imageView,
			Sampler = sampler
		};

		var write = new WriteDescriptorSet
		{
			SType = StructureType.WriteDescriptorSet,
			DstSet = descriptorSet,
			DstBinding = 0,
			DstArrayElement = 0,
			DescriptorCount = 1,
			DescriptorType = DescriptorType.CombinedImageSampler,
			PImageInfo = &imageInfo
		};

		vk.UpdateDescriptorSets(device, 1, &write, 0, null);
	}
}

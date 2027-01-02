using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Base;



public static class DescriptorSetLayoutExtensions
{
	public static unsafe DescriptorSetLayout CreateDescriptorSetLayout(
		this VkDevice vkDevice,
		Vk vk,
		DescriptorSetLayoutBinding[] bindings,
		DescriptorBindingFlags[]? descriptorBindingFlagsArray = null
	)
	{
		fixed (DescriptorBindingFlags* flagsPointer = descriptorBindingFlagsArray)
		fixed (DescriptorSetLayoutBinding* bindingsPtr = bindings)
		{
			using var chain = Chain.Create(
				new DescriptorSetLayoutCreateInfo
				{
					SType = StructureType.DescriptorSetLayoutCreateInfo,
					BindingCount = (uint)bindings.Length,
					PBindings = bindingsPtr
				}
			);

			if (descriptorBindingFlagsArray != null)
			{
				chain.Add(
					new DescriptorSetLayoutBindingFlagsCreateInfo
					{
						SType = StructureType.DescriptorSetLayoutBindingFlagsCreateInfo,
						BindingCount = (uint)descriptorBindingFlagsArray.Length,
						PBindingFlags = flagsPointer
					}
				);
			}

			var descriptorSetLayoutCreateInfo = chain.Head;
			vk.CreateDescriptorSetLayout(
					vkDevice,
					in descriptorSetLayoutCreateInfo,
					null,
					out var descriptorSetLayout
				)
				.EnsureSuccess();

			return descriptorSetLayout;
		}
	}


	public static unsafe DescriptorPool CreateDescriptorPool(
		this VkDevice vkDevice,
		Vk vk,
		IEnumerable<DescriptorSetLayoutBinding> descriptorSetLayoutBindings,
		int amountOfDescriptorSets = 1
	)
	{
		var descriptorPoolSizes =
			descriptorSetLayoutBindings
				.GroupBy(x => x.DescriptorType)
				.Select(x =>
					new DescriptorPoolSize
					{
						Type = x.Key,
						DescriptorCount = (uint)(
							amountOfDescriptorSets *
							Enumerable.Sum(x, layout => layout.DescriptorCount)
						)
					}
				)
				.ToArray();


		DescriptorPool descriptorPool;
		fixed (DescriptorPoolSize* poolSizesPtr = descriptorPoolSizes)
		{
			var descriptorPoolCreateInfo =
				new DescriptorPoolCreateInfo
				{
					SType = StructureType.DescriptorPoolCreateInfo,
					PoolSizeCount = (uint)descriptorPoolSizes.Length,
					PPoolSizes = poolSizesPtr,
					MaxSets = (uint)amountOfDescriptorSets
				};

			vk.CreateDescriptorPool(
					vkDevice,
					in descriptorPoolCreateInfo,
					null,
					out descriptorPool
				)
				.EnsureSuccess();
		}

		return descriptorPool;
	}


	public static unsafe DescriptorSet AllocateDescriptorSet(
		this VkDevice vkDevice,
		Vk vk,
		DescriptorSetLayout descriptorSetLayout,
		DescriptorPool descriptorPool
	)
	{
		var descriptorSetAllocateInfo =
			new DescriptorSetAllocateInfo
			{
				SType = StructureType.DescriptorSetAllocateInfo,
				PSetLayouts = &descriptorSetLayout,
				DescriptorPool = descriptorPool,
				DescriptorSetCount = 1u
			};

		vk.AllocateDescriptorSets(
				vkDevice,
				in descriptorSetAllocateInfo,
				out var descriptorSet
			)
			.EnsureSuccess();

		return descriptorSet;
	}
}


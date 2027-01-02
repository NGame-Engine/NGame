using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Pipelines;



public class VkDescriptorSetLayoutBuilder(
	Vk vk,
	VkDevice vkDevice
)
{
	private readonly List<DescriptorSetLayoutBinding> _bindings = [];
	private DescriptorBindingFlags[]? _descriptorBindingFlagsArray;


	public VkDescriptorSetLayoutBuilder WithBindings(params DescriptorSetLayoutBinding[] bindings)
	{
		_bindings.AddRange(bindings);
		return this;
	}


	public VkDescriptorSetLayoutBuilder WithDescriptorBindingFlags(params DescriptorBindingFlags[] flags)
	{
		if (flags.Length != _bindings.Count)
		{
			throw new ArgumentException("Incorrect amount of flags", nameof(flags));
		}

		_descriptorBindingFlagsArray = flags;
		return this;
	}


	public unsafe VkDescriptorSetLayout Build()
	{
		var bindings = _bindings.ToArray();

		fixed (DescriptorBindingFlags* flagsPointer = _descriptorBindingFlagsArray)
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

			if (_descriptorBindingFlagsArray != null)
			{
				chain.Add(
					new DescriptorSetLayoutBindingFlagsCreateInfo
					{
						SType = StructureType.DescriptorSetLayoutBindingFlagsCreateInfo,
						BindingCount = (uint)_descriptorBindingFlagsArray.Length,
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

			return new VkDescriptorSetLayout(bindings, descriptorSetLayout);
		}
	}
}


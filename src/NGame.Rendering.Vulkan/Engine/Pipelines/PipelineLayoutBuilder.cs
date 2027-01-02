using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Pipelines;



public class PipelineLayoutBuilder(Vk vk, VkDevice vkDevice)
{
	private DescriptorSetLayout[]? _descriptorSetLayouts;
	private PushConstantRange[]? _pushConstantRanges;
	private PipelineLayoutCreateFlags _pipelineLayoutCreateFlags = PipelineLayoutCreateFlags.None;


	public PipelineLayoutBuilder WithLayouts(
		params DescriptorSetLayout[] descriptorSetLayouts
	)
	{
		_descriptorSetLayouts = descriptorSetLayouts;
		return this;
	}


	public PipelineLayoutBuilder WithPushConstants(
		params PushConstantRange[]? pushConstantRanges
	)
	{
		_pushConstantRanges = pushConstantRanges;
		return this;
	}


	public PipelineLayoutBuilder WithFlags(
		PipelineLayoutCreateFlags pipelineLayoutCreateFlags
	)
	{
		_pipelineLayoutCreateFlags = pipelineLayoutCreateFlags;
		return this;
	}


	public unsafe PipelineLayout Build()
	{
		_descriptorSetLayouts ??= [];
		_pushConstantRanges ??= [];

		fixed (DescriptorSetLayout* layoutsPointer = _descriptorSetLayouts)
		fixed (PushConstantRange* pushConstantRangesPointer = _pushConstantRanges)
		{
			var pipelineLayoutInfo = new PipelineLayoutCreateInfo
			{
				SType = StructureType.PipelineLayoutCreateInfo,
				Flags = _pipelineLayoutCreateFlags,
				SetLayoutCount = (uint)_descriptorSetLayouts.Length,
				PSetLayouts = layoutsPointer,
				PushConstantRangeCount = (uint)_pushConstantRanges.Length,
				PPushConstantRanges = pushConstantRangesPointer
			};

			vk.CreatePipelineLayout(
					vkDevice,
					in pipelineLayoutInfo,
					null,
					out var pipelineLayout
				)
				.EnsureSuccess();

			return pipelineLayout;
		}
	}
}


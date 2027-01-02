using System.Runtime.InteropServices;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Engine.Pipelines;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace NGame.Rendering.Vulkan;



internal static unsafe class VulkanGraphicsPipelineHelper
{
	public static PipelineLayout CreatePipelineLayout(
		VulkanGraphicsContext context,
		DescriptorSetLayout[] setLayouts,
		PushConstantRange[] pushConstantRanges
	) =>
		new PipelineLayoutBuilder(context.Vk, context.Device)
			.WithLayouts(setLayouts)
			.WithPushConstants(pushConstantRanges)
			.Build();


	public static Pipeline CreatePipeline(
		VulkanGraphicsContext context,
		RenderPass renderPass,
		PipelineLayout layout,
		string vertexShaderResource,
		string fragmentShaderResource,
		PrimitiveTopology topology,
		bool hasVertexInput = false,
		uint vertexStride = 0,
		VertexInputAttributeDescription[]? vertexAttributes = null
	)
	{
		var vk = context.Vk;
		var device = context.Device;

		var vertexCode = VulkanShaderSources.Load(vertexShaderResource);
		var fragmentCode = VulkanShaderSources.Load(fragmentShaderResource);

		var vertexShader = ShaderHelper.CreateShaderModule(vk, device, vertexCode);
		var fragmentShader = ShaderHelper.CreateShaderModule(vk, device, fragmentCode);

		var entryPoint = (byte*)Marshal.StringToHGlobalAnsi("main");

		var stages = new[]
		{
			new PipelineShaderStageCreateInfo
			{
				SType = StructureType.PipelineShaderStageCreateInfo,
				Stage = ShaderStageFlags.VertexBit,
				Module = vertexShader,
				PName = entryPoint
			},
			new PipelineShaderStageCreateInfo
			{
				SType = StructureType.PipelineShaderStageCreateInfo,
				Stage = ShaderStageFlags.FragmentBit,
				Module = fragmentShader,
				PName = entryPoint
			}
		};

		var vertexBinding = new VertexInputBindingDescription
		{
			Binding = 0,
			Stride = vertexStride,
			InputRate = VertexInputRate.Vertex
		};

		var attributeArray = vertexAttributes ?? [];

		fixed (PipelineShaderStageCreateInfo* stagesPointer = stages)
		fixed (VertexInputAttributeDescription* attributesPointer = attributeArray)
		{
			var vertexInputInfo = new PipelineVertexInputStateCreateInfo
			{
				SType = StructureType.PipelineVertexInputStateCreateInfo,
				VertexBindingDescriptionCount = hasVertexInput ? 1u : 0u,
				PVertexBindingDescriptions = hasVertexInput ? &vertexBinding : null,
				VertexAttributeDescriptionCount = hasVertexInput
					? (uint)attributeArray.Length
					: 0u,
				PVertexAttributeDescriptions = hasVertexInput ? attributesPointer : null
			};

			var inputAssembly = new PipelineInputAssemblyStateCreateInfo
			{
				SType = StructureType.PipelineInputAssemblyStateCreateInfo,
				Topology = topology,
				PrimitiveRestartEnable = false
			};

			var viewport = new Viewport
			{
				X = 0,
				Y = 0,
				Width = 1,
				Height = 1,
				MinDepth = 0,
				MaxDepth = 1
			};
			var scissor = new Rect2D
			{
				Offset = { X = 0, Y = 0 },
				Extent = { Width = 1, Height = 1 }
			};
			var viewportState = new PipelineViewportStateCreateInfo
			{
				SType = StructureType.PipelineViewportStateCreateInfo,
				ViewportCount = 1,
				PViewports = &viewport,
				ScissorCount = 1,
				PScissors = &scissor
			};

			var rasterizer = new PipelineRasterizationStateCreateInfo
			{
				SType = StructureType.PipelineRasterizationStateCreateInfo,
				DepthClampEnable = false,
				RasterizerDiscardEnable = false,
				PolygonMode = PolygonMode.Fill,
				CullMode = CullModeFlags.None,
				FrontFace = FrontFace.Clockwise,
				DepthBiasEnable = false,
				LineWidth = 1
			};

			var multisampling = new PipelineMultisampleStateCreateInfo
			{
				SType = StructureType.PipelineMultisampleStateCreateInfo,
				RasterizationSamples = SampleCountFlags.Count1Bit,
				SampleShadingEnable = false
			};

			var colorBlendAttachment = new PipelineColorBlendAttachmentState
			{
				ColorWriteMask =
					ColorComponentFlags.RBit |
					ColorComponentFlags.GBit |
					ColorComponentFlags.BBit |
					ColorComponentFlags.ABit,
				BlendEnable = true,
				SrcColorBlendFactor = BlendFactor.SrcAlpha,
				DstColorBlendFactor = BlendFactor.OneMinusSrcAlpha,
				ColorBlendOp = BlendOp.Add,
				SrcAlphaBlendFactor = BlendFactor.One,
				DstAlphaBlendFactor = BlendFactor.OneMinusSrcAlpha,
				AlphaBlendOp = BlendOp.Add
			};

			var colorBlending = new PipelineColorBlendStateCreateInfo
			{
				SType = StructureType.PipelineColorBlendStateCreateInfo,
				LogicOpEnable = false,
				LogicOp = LogicOp.Copy,
				AttachmentCount = 1,
				PAttachments = &colorBlendAttachment
			};

			var dynamicStates = stackalloc DynamicState[2];
			dynamicStates[0] = DynamicState.Viewport;
			dynamicStates[1] = DynamicState.Scissor;
			var dynamicState = new PipelineDynamicStateCreateInfo
			{
				SType = StructureType.PipelineDynamicStateCreateInfo,
				DynamicStateCount = 2,
				PDynamicStates = dynamicStates
			};

			var depthStencil = new PipelineDepthStencilStateCreateInfo
			{
				SType = StructureType.PipelineDepthStencilStateCreateInfo,
				DepthTestEnable = false,
				DepthWriteEnable = false,
				DepthCompareOp = CompareOp.Always,
				DepthBoundsTestEnable = false,
				StencilTestEnable = false
			};

			var pipelineInfo = new GraphicsPipelineCreateInfo
			{
				SType = StructureType.GraphicsPipelineCreateInfo,
				StageCount = 2,
				PStages = stagesPointer,
				PVertexInputState = &vertexInputInfo,
				PInputAssemblyState = &inputAssembly,
				PViewportState = &viewportState,
				PRasterizationState = &rasterizer,
				PMultisampleState = &multisampling,
				PDepthStencilState = &depthStencil,
				PColorBlendState = &colorBlending,
				PDynamicState = &dynamicState,
				Layout = layout,
				RenderPass = renderPass,
				Subpass = 0
			};

			vk.CreateGraphicsPipelines(
				device,
				default,
				1,
				&pipelineInfo,
				null,
				out var pipeline
			).EnsureSuccess();

			vk.DestroyShaderModule(device, vertexShader, null);
			vk.DestroyShaderModule(device, fragmentShader, null);
			Marshal.FreeHGlobal((nint)entryPoint);

			return pipeline;
		}
	}


	public static void SetFullViewport(
		VulkanGraphicsContext context,
		CommandBuffer commandBuffer,
		Extent2D extent
	)
	{
		var viewport = new Viewport
		{
			X = 0,
			Y = 0,
			Width = extent.Width,
			Height = extent.Height,
			MinDepth = 0,
			MaxDepth = 1
		};
		context.Vk.CmdSetViewport(commandBuffer, 0, 1, &viewport);
	}


	public static void SetScissor(
		VulkanGraphicsContext context,
		CommandBuffer commandBuffer,
		Extent2D extent,
		ScissorRect? scissor
	)
	{
		var rect = scissor is { } value
			? new Rect2D
			{
				Offset =
				{
					X = Math.Clamp(value.X, 0, (int)extent.Width),
					Y = Math.Clamp(value.Y, 0, (int)extent.Height)
				},
				Extent =
				{
					Width = (uint)Math.Max(
						0,
						Math.Min(value.Width, (int)extent.Width - Math.Clamp(value.X, 0, (int)extent.Width))
					),
					Height = (uint)Math.Max(
						0,
						Math.Min(value.Height, (int)extent.Height - Math.Clamp(value.Y, 0, (int)extent.Height))
					)
				}
			}
			: new Rect2D
			{
				Offset = { X = 0, Y = 0 },
				Extent = extent
			};

		context.Vk.CmdSetScissor(commandBuffer, 0, 1, &rect);
	}
}

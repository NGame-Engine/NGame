using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Pipelines;



public static class ShaderHelper
{
	public static unsafe ShaderModule CreateShaderModule(
		Vk vk,
		VkDevice vkDevice,
		byte[] code
	)
	{
		var createInfo = new ShaderModuleCreateInfo
		{
			SType = StructureType.ShaderModuleCreateInfo,
			CodeSize = (nuint)code.Length
		};

		ShaderModule shaderModule;

		fixed (byte* codePtr = code)
		{
			createInfo.PCode = (uint*)codePtr;

			vk.CreateShaderModule(
					vkDevice,
					in createInfo,
					null,
					out shaderModule
				)
				.EnsureSuccess();
		}

		return shaderModule;
	}
}


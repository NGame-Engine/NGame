using Microsoft.Extensions.Logging;
using NGame.Rendering.Vulkan.Engine;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;



public sealed class BufferDeviceAddressExt(
	ILogger<BufferDeviceAddressExt> logger,
	VulkanOptions vulkanOptions
)
{
	private bool CanUseBufferDeviceAddress { get; } =
		vulkanOptions.ApiVersion >= Vk.Version12 ||
		vulkanOptions.HasExtension(KhrBufferDeviceAddress.ExtensionName);


	public bool Validate(BufferUsageFlags bufferUsageFlags)
	{
		if (CanUseBufferDeviceAddress) return true;

		if (bufferUsageFlags.HasFlag(BufferUsageFlags.ShaderDeviceAddressBit) == false)
		{
			return true;
		}

		logger.LogWarning(
			"Buffer with {BufferUsage} needs extension {Extension} or Vulkan API version 1.2 and up",
			BufferUsageFlags.ShaderDeviceAddressBit,
			KhrBufferDeviceAddress.ExtensionName
		);
		return false;
	}
}


using Silk.NET.Core;

namespace NGame.Rendering.Vulkan.Base;



public interface IVulkanCapabilityProvider
{
	Version32 ApiVersion { get; }
	bool HasExtension(string extensionName);
}


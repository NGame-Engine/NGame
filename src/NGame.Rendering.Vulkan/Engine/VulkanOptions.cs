using Silk.NET.Core;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace NGame.Rendering.Vulkan.Engine;



public sealed class VulkanOptions
{
	public string ApplicationName { get; init; } = "NGame";
	public Version32 ApiVersion { get; init; } = Vk.Version12;
	public bool ValidationIsEnabled { get; init; }
	public IReadOnlyList<string> ValidationLayers { get; init; } =
		["VK_LAYER_KHRONOS_validation"];

	public HashSet<string> RequiredDeviceExtensions { get; } =
		[KhrSwapchain.ExtensionName];


	public void RequireDeviceExtension(string extensionName) =>
		RequiredDeviceExtensions.Add(extensionName);


	public bool HasExtension(string extensionName) =>
		RequiredDeviceExtensions.Contains(extensionName);
}

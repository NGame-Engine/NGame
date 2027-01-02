using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices;



public class VkSurfaceKhr(SurfaceKHR surfaceKhr)
{
	public SurfaceKHR SurfaceKhr { get; } = surfaceKhr;


	public static implicit operator SurfaceKHR(VkSurfaceKhr vkSurfaceKhr) =>
		vkSurfaceKhr.SurfaceKhr;
}


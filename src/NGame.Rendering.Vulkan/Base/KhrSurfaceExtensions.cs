using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace NGame.Rendering.Vulkan.Base;



public static class KhrSurfaceExtensions
{
	public static unsafe SurfaceFormatKHR[] GetSurfaceFormats(
		this KhrSurface khrSurface,
		SurfaceKHR surfaceKhr,
		PhysicalDevice physicalDevice
	)
	{
		uint formatCount = 0;

		khrSurface
			.GetPhysicalDeviceSurfaceFormats(
				physicalDevice,
				surfaceKhr,
				ref formatCount,
				null
			)
			.EnsureSuccess();

		if (formatCount == 0) return [];


		var formats = new SurfaceFormatKHR[formatCount];

		fixed (SurfaceFormatKHR* formatsPtr = formats)
		{
			khrSurface.GetPhysicalDeviceSurfaceFormats(
				physicalDevice,
				surfaceKhr,
				ref formatCount,
				formatsPtr
			);
		}

		return formats;
	}


	public static unsafe PresentModeKHR[] GetPresentModes(
		this KhrSurface khrSurface,
		SurfaceKHR surfaceKhr,
		PhysicalDevice physicalDevice
	)
	{
		uint presentModeCount = 0;
		khrSurface.GetPhysicalDeviceSurfacePresentModes(
			physicalDevice,
			surfaceKhr,
			ref presentModeCount,
			null
		);

		if (presentModeCount == 0) return [];


		var presentModes = new PresentModeKHR[presentModeCount];
		fixed (PresentModeKHR* formatsPtr = presentModes)
		{
			khrSurface.GetPhysicalDeviceSurfacePresentModes(
				physicalDevice,
				surfaceKhr,
				ref presentModeCount,
				formatsPtr
			);
		}

		return presentModes;
	}
}


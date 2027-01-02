using NGame.Rendering.Vulkan.Engine.Helpers;
using Silk.NET.Core.Contexts;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace NGame.Rendering.Vulkan.Devices;



public class VkSurfaceKhrFactory(
	KhrSurface khrSurface,
	IVkSurface vkSurface,
	VkInstance vkInstance,
	IVkInstanceDisposer vkInstanceDisposer
)
{
	public unsafe VkSurfaceKhr Create()
	{
		var surfaceKhr =
			vkSurface
				.Create<AllocationCallbacks>(vkInstance.Instance.ToHandle(), null)
				.ToSurface();

		vkInstanceDisposer.RegisterAppDisposalAction(_ =>
			khrSurface.DestroySurface(vkInstance, surfaceKhr, null));

		return new VkSurfaceKhr(surfaceKhr);
	}
}


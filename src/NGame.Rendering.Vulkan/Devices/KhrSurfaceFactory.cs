using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace NGame.Rendering.Vulkan.Devices;



public class KhrSurfaceFactory(
	Vk vk,
	VkInstance vkInstance
)
{
	public KhrSurface Create()
	{
		if (!vk.TryGetInstanceExtension<KhrSurface>(vkInstance, out var khrSurface))
		{
			throw new NotSupportedException("KHR_surface extension not found.");
		}

		if (khrSurface == null)
		{
			throw new InvalidOperationException("khrSurface null");
		}

		return khrSurface;
	}
}


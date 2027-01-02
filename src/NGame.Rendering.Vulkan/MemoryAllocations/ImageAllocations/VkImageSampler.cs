using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.ImageAllocations;



public class VkImageSampler(
	VkImage vkImage,
	ImageView imageView,
	Sampler sampler
)
{
	public VkImage VkImage { get; } = vkImage;
	public ImageView ImageView { get; } = imageView;
	public Sampler Sampler { get; } = sampler;
}


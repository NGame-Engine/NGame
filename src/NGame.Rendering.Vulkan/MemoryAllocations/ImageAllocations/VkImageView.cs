using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.ImageAllocations;



public class VkImageView(
	VkImage vkImage,
	ImageView imageView
)
{
	public VkImage VkImage { get; } = vkImage;
	public ImageView ImageView { get; } = imageView;
}


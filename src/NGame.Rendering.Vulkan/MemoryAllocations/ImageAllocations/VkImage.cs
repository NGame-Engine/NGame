using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.ImageAllocations;



public class VkImage(
	Image image,
	DeviceMemorySpot deviceMemorySpot,
	Extent3D extent,
	Format format,
	uint mipLevels
)
{
	public Image Image { get; } = image;
	public DeviceMemorySpot DeviceMemorySpot { get; } = deviceMemorySpot;
	public Extent3D Extent { get; } = extent;
	public Format Format { get; } = format;
	public uint MipLevels { get; } = mipLevels;
}


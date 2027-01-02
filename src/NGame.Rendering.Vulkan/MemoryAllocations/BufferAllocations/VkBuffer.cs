using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;



public class VkBuffer(
	Buffer buffer,
	DeviceMemorySpot deviceMemorySpot,
	ByteSize size
)
{
	public Buffer Buffer { get; } = buffer;
	public DeviceMemorySpot DeviceMemorySpot { get; } = deviceMemorySpot;
	public ByteSize Size { get; } = size;
}


using NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;

namespace NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;



public class BufferRange(
	VkBuffer vkBuffer,
	ulong offset,
	int vertexOffset,
	ulong size
)
{
	public VkBuffer VkBuffer { get; } = vkBuffer;
	public ulong Offset { get; } = offset;
	public int VertexOffset { get; } = vertexOffset;
	public ulong Size { get; } = size;
}


using NGame.Rendering.Vulkan.Base;

namespace NGame.Rendering.Vulkan.MemoryAllocations;



public class MemoryAllocatorOptions
{
	public ByteSize MeshBufferSize { get; set; } = ByteSize.FromMebiByte(64);
	public ByteSize CommonImageBufferSize { get; set; } = ByteSize.FromMebiByte(128);

	public ByteSize SmallHeapMaxSize { get; set; } =
		ByteSize.FromGibiByte(1UL);

	public ByteSize DefaultLargeHeapBlockSize { get; set; } =
		ByteSize.FromMebiByte(256UL);

	public ByteSize MinAlignment { get; set; } = ByteSize.FromByte(1UL);
	public bool CanUseAmdDeviceCoherent { get; set; } = false;
}


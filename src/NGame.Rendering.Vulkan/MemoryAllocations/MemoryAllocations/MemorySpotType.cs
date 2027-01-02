using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public enum MemorySpotType
{
	Free = 0,
	Unknown = 1,
	IndirectBuffer = 2,
	MeshBuffer = 3,
	StorageBuffer = 4,
	UniformBuffer = 5,
	OtherBuffer = 6,
	LinearImage = 7,
	OptimalDepthStencilImage = 8,
	OptimalAttachmentImage = 9,
	OptimalStorageImage = 10,
	OptimalSampledImage = 11,
	OtherOptimalImage = 12
}



public static class MemorySpotTypeExtensions
{
	public static bool? IsLinear(this MemorySpotType memorySpotType) =>
		memorySpotType switch
		{
			MemorySpotType.IndirectBuffer => true,
			MemorySpotType.MeshBuffer => true,
			MemorySpotType.StorageBuffer => true,
			MemorySpotType.UniformBuffer => true,
			MemorySpotType.OtherBuffer => true,
			MemorySpotType.LinearImage => true,
			MemorySpotType.OptimalDepthStencilImage => false,
			MemorySpotType.OptimalAttachmentImage => false,
			MemorySpotType.OptimalStorageImage => false,
			MemorySpotType.OptimalSampledImage => false,
			MemorySpotType.OtherOptimalImage => false,
			_ => null
		};


	public static MemorySpotType GetMemorySpotType(this ImageCreateInfo imageCreateInfo)
	{
		if (imageCreateInfo.Tiling == ImageTiling.Linear)
		{
			return MemorySpotType.LinearImage;
		}

		var imageUsageFlags = imageCreateInfo.Usage;


		if (imageUsageFlags.HasFlag(ImageUsageFlags.DepthStencilAttachmentBit))
		{
			return MemorySpotType.OptimalDepthStencilImage;
		}

		if (imageUsageFlags.HasFlag(ImageUsageFlags.InputAttachmentBit) ||
			imageUsageFlags.HasFlag(ImageUsageFlags.TransientAttachmentBit) ||
			imageUsageFlags.HasFlag(ImageUsageFlags.ColorAttachmentBit))
		{
			return MemorySpotType.OptimalAttachmentImage;
		}

		if (imageUsageFlags.HasFlag(ImageUsageFlags.StorageBit))
		{
			return MemorySpotType.OptimalStorageImage;
		}

		if (imageUsageFlags.HasFlag(ImageUsageFlags.SampledBit))
		{
			return MemorySpotType.OptimalSampledImage;
		}


		return MemorySpotType.OtherOptimalImage;
	}


	public static MemorySpotType GetMemorySpotType(this BufferUsageFlags bufferUsageFlags)
	{
		if (bufferUsageFlags.HasFlag(BufferUsageFlags.IndirectBufferBit))
		{
			return MemorySpotType.IndirectBuffer;
		}

		if (bufferUsageFlags.HasFlag(BufferUsageFlags.VertexBufferBit) ||
			bufferUsageFlags.HasFlag(BufferUsageFlags.IndexBufferBit))
		{
			return MemorySpotType.MeshBuffer;
		}

		if (bufferUsageFlags.HasFlag(BufferUsageFlags.StorageBufferBit) ||
			bufferUsageFlags.HasFlag(BufferUsageFlags.StorageTexelBufferBit))
		{
			return MemorySpotType.StorageBuffer;
		}

		if (bufferUsageFlags.HasFlag(BufferUsageFlags.UniformBufferBit) ||
			bufferUsageFlags.HasFlag(BufferUsageFlags.UniformTexelBufferBit))
		{
			return MemorySpotType.UniformBuffer;
		}


		return MemorySpotType.OtherBuffer;
	}
}


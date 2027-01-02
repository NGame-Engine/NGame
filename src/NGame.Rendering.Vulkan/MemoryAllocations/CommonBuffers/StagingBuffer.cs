using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.Engine.Queues;
using NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;



public class StagingBuffer(
	Vk vk,
	VkDevice vkDevice,
	BufferAllocator bufferAllocator,
	QueueManager queueManager
) : IDisposable
{
	private VkBuffer? VkBuffer { get; set; }
	private bool IsHostCoherent { get; set; }
	private IntPtr MappedPointer { get; set; }


	public unsafe void CopyDataToBuffer<TUnmanaged>(
		TUnmanaged[] items,
		Buffer destinationBuffer,
		ulong offset
	) where TUnmanaged : unmanaged
	{
		var bytes = MemoryMarshal.AsBytes(items.AsSpan());
		var sizeInByte = bytes.Length;
		var vkBuffer = GetVkBuffer(sizeInByte);

		var mappedBuffer = new Span<byte>((void*)MappedPointer, sizeInByte);
		bytes.CopyTo(mappedBuffer);

		if (IsHostCoherent == false)
		{
			var mappedMemoryRange =
				new MappedMemoryRange
				{
					SType = StructureType.MappedMemoryRange,
					Memory = vkBuffer.DeviceMemorySpot.VkDeviceMemory.DeviceMemory,
					Size = (ulong)sizeInByte,
					Offset = 0
				};

			vk.FlushMappedMemoryRanges(
				vkDevice,
				1,
				in mappedMemoryRange
			);
		}

		queueManager.SubmitTransferCommands(commandBuffer =>
		{
			var bufferCopy =
				new BufferCopy
				{
					Size = (ulong)sizeInByte,
					DstOffset = offset
				};

			vk.CmdCopyBuffer(
				commandBuffer,
				vkBuffer.Buffer,
				destinationBuffer,
				1,
				in bufferCopy
			);
		});
	}


	public unsafe void CopyDataToImage(
		ReadOnlySpan<byte> data,
		Image destinationImage,
		Extent3D extent
	)
	{
		var sizeInByte = data.Length;
		var vkBuffer = GetVkBuffer(sizeInByte);

		var mappedBuffer = new Span<byte>((void*)MappedPointer, sizeInByte);
		data.CopyTo(mappedBuffer);

		if (IsHostCoherent == false)
		{
			var mappedMemoryRange =
				new MappedMemoryRange
				{
					SType = StructureType.MappedMemoryRange,
					Memory = vkBuffer.DeviceMemorySpot.VkDeviceMemory.DeviceMemory,
					Size = (ulong)sizeInByte,
					Offset = 0
				};

			vk.FlushMappedMemoryRanges(
				vkDevice,
				1,
				in mappedMemoryRange
			);
		}

		queueManager.SubmitTransferCommands(commandBuffer =>
		{
			var bufferImageCopy =
				new BufferImageCopy
				{
					BufferOffset = 0,
					BufferRowLength = 0,
					BufferImageHeight = 0,
					ImageSubresource =
					{
						AspectMask = ImageAspectFlags.ColorBit,
						MipLevel = 0,
						BaseArrayLayer = 0,
						LayerCount = 1
					},
					ImageOffset = new Offset3D(0, 0, 0),
					ImageExtent = extent
				};

			vk.CmdCopyBufferToImage(
				commandBuffer,
				vkBuffer.Buffer,
				destinationImage,
				ImageLayout.TransferDstOptimal,
				1,
				in bufferImageCopy
			);
		});
	}


	private VkBuffer GetVkBuffer(int requiredSize)
	{
		if ((int?)VkBuffer?.Size.InByte > requiredSize) return VkBuffer;

		Dispose();

		VkBuffer =
			bufferAllocator.CreateBuffer(
				new BufferCreateInfo
				{
					SType = StructureType.BufferCreateInfo,
					Size = BitOperations.RoundUpToPowerOf2((ulong)requiredSize),
					Usage = BufferUsageFlags.TransferSrcBit,
					SharingMode = SharingMode.Exclusive
				},
				new AllocationCreateInfo
				{
					HostAccess = HostAccess.SequentialWrite
				},
				nameof(StagingBuffer)
			)
			?? throw new InvalidOperationException();


		IsHostCoherent =
			VkBuffer
				.DeviceMemorySpot
				.VkDeviceMemory
				.VkMemoryType
				.HasFlag(MemoryPropertyFlags.HostCoherentBit);

		MappedPointer = VkBuffer.DeviceMemorySpot.MapMemory(vk, vkDevice);

		return VkBuffer;
	}


	public void Dispose()
	{
		if (VkBuffer == null) return;

		VkBuffer.DeviceMemorySpot.UnmapMemory(vk, vkDevice);
		bufferAllocator.FreeBuffer(VkBuffer);
	}
}


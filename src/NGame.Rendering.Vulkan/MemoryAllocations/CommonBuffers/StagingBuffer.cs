using System.Numerics;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;



internal readonly record struct StagingBufferSlice(
	Buffer Buffer,
	ulong Offset,
	ulong Size
);



internal sealed class StagingBuffer(
	Vk vk,
	VkDevice vkDevice,
	BufferAllocator bufferAllocator,
	int frameSlotCount
) : IDisposable
{
	private const ulong Alignment = 16;

	private readonly StagingSlot[] _slots = CreateSlots(frameSlotCount);


	public void BeginBatch(int frameSlot, ulong requiredSize)
	{
		var slot = GetSlot(frameSlot);
		slot.UsedBytes = 0;

		if (requiredSize == 0) return;

		var requiredCapacity = AlignUp(requiredSize);
		if (slot.Buffer is { } existing && existing.Size.InByte >= requiredCapacity)
		{
			return;
		}

		ReleaseSlot(slot);

		var buffer = bufferAllocator.CreateBuffer(
				new BufferCreateInfo
				{
					SType = StructureType.BufferCreateInfo,
					Size = BitOperations.RoundUpToPowerOf2(requiredCapacity),
					Usage = BufferUsageFlags.TransferSrcBit,
					SharingMode = SharingMode.Exclusive
				},
				new AllocationCreateInfo
				{
					HostAccess = HostAccess.SequentialWrite,
					FlagsRequired = MemoryPropertyFlags.HostCoherentBit
				},
				nameof(StagingBuffer)
			)
			?? throw new InvalidOperationException();

		slot.Buffer = buffer;
		slot.MappedPointer = buffer.DeviceMemorySpot.MapMemory(vk, vkDevice);
	}


	public unsafe StagingBufferSlice Write(
		int frameSlot,
		ReadOnlySpan<byte> data
	)
	{
		var slot = GetSlot(frameSlot);
		if (slot.Buffer is not { } buffer)
		{
			throw new InvalidOperationException("Staging buffer batch has not been started.");
		}

		var offset = AlignUp(slot.UsedBytes);
		var size = (ulong)data.Length;
		if (offset + size > buffer.Size.InByte)
		{
			throw new InvalidOperationException("Staging buffer batch capacity exceeded.");
		}

		var mapped = new Span<byte>((void*)(slot.MappedPointer + (nint)offset), data.Length);
		data.CopyTo(mapped);
		slot.UsedBytes = offset + size;

		return new StagingBufferSlice(buffer.Buffer, offset, size);
	}


	public void Dispose()
	{
		foreach (var slot in _slots)
		{
			ReleaseSlot(slot);
		}
	}


	private StagingSlot GetSlot(int frameSlot)
	{
		if ((uint)frameSlot >= (uint)_slots.Length)
		{
			throw new ArgumentOutOfRangeException(nameof(frameSlot));
		}

		return _slots[frameSlot];
	}


	private void ReleaseSlot(StagingSlot slot)
	{
		if (slot.Buffer == null) return;

		slot.Buffer.DeviceMemorySpot.UnmapMemory(vk, vkDevice);
		bufferAllocator.FreeBuffer(slot.Buffer);
		slot.Buffer = null;
		slot.MappedPointer = 0;
		slot.UsedBytes = 0;
	}


	private static StagingSlot[] CreateSlots(int count)
	{
		if (count <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(count));
		}

		var slots = new StagingSlot[count];
		for (var index = 0; index < slots.Length; index++)
		{
			slots[index] = new StagingSlot();
		}

		return slots;
	}


	private static ulong AlignUp(ulong value) =>
		(value + Alignment - 1) & ~(Alignment - 1);



	private sealed class StagingSlot
	{
		public VkBuffer? Buffer { get; set; }
		public nint MappedPointer { get; set; }
		public ulong UsedBytes { get; set; }
	}
}

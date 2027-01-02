using NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;

namespace NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;



public unsafe class MappedBuffer<TObject>(
	VkBuffer vkBuffer,
	int bytesPerObject,
	int capacity,
	IntPtr pointer
) where TObject : unmanaged
{
	public VkBuffer VkBuffer { get; } = vkBuffer;
	public VkBuffer BufferAllocation => VkBuffer;
	public int BytesPerObject { get; } = bytesPerObject;
	public int OccupiedSlots { get; private set; }


	public int? AddObject(TObject bufferObject)
	{
		if (OccupiedSlots == capacity) return null;

		var index = OccupiedSlots;
		OccupiedSlots++;

		var objectPointer = GetObjectPointer<TObject>(index);
		*objectPointer = bufferObject;

		return index;
	}


	public void UpdateObject(int index, TObject bufferObject)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(index);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(
			index, capacity);

		var objectPointer = GetObjectPointer<TObject>(index);
		*objectPointer = bufferObject;
	}


	public TObject* GetMappedPointer(int index) =>
		GetObjectPointer<TObject>(index);


	public void RemoveObject(int index)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(index);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(
			index, OccupiedSlots);

		var bytePointer = GetObjectPointer<byte>(index);
		var lengthOfBytesToMove = (OccupiedSlots - index - 1) * BytesPerObject;

		Buffer.MemoryCopy(
			bytePointer + BytesPerObject,
			bytePointer,
			lengthOfBytesToMove,
			lengthOfBytesToMove
		);

		OccupiedSlots--;
	}


	private TUnmanaged* GetObjectPointer<TUnmanaged>(int index)
		where TUnmanaged : unmanaged
	{
		if (pointer == nint.Zero) throw new InvalidOperationException();

		var offsetInBytes = index * BytesPerObject;
		var voidPointer = pointer + offsetInBytes;
		return (TUnmanaged*)voidPointer;
	}
}


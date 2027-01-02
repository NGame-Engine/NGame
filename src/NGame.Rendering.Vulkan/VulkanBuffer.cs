using NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;
using VkBuffer = NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations.VkBuffer;

namespace NGame.Rendering.Vulkan;



internal sealed unsafe class VulkanBuffer<T> : IDisposable
	where T : unmanaged
{
	private static readonly int ElementSize = System.Runtime.CompilerServices.Unsafe.SizeOf<T>();

	private readonly VulkanGraphicsContext _context;
	private readonly bool _mapped;
	private readonly BufferUsageFlags _usage;

	private VkBuffer? _buffer;
	private T* _mappedPointer;
	private int _capacity;
	private bool _disposed;


	public VkBuffer Buffer =>
		_buffer ?? throw new InvalidOperationException("Buffer is not allocated.");

	public int Capacity => _capacity;


	public VulkanBuffer(
		VulkanGraphicsContext context,
		int capacity,
		BufferUsageFlags usage,
		string name,
		bool mapped
	)
	{
		_context = context;
		_usage = usage;
		_mapped = mapped;

		if (capacity > 0)
		{
			Allocate(capacity, name);
		}
	}


	public Span<T> GetSpan() =>
		new(_mappedPointer, _capacity);


	public void EnsureCapacity(int capacity, string name)
	{
		if (capacity <= _capacity && _buffer != null) return;

		var newCapacity = Math.Max(capacity, Math.Max(_capacity * 2, 16));
		Release();
		Allocate(newCapacity, name);
	}


	public void Upload(ReadOnlySpan<T> data, string name)
	{
		if (data.Length == 0) return;

		EnsureCapacity(data.Length, name);
		data.CopyTo(GetSpan());
	}


	private void Allocate(int capacity, string name)
	{
		var createInfo = new BufferCreateInfo
		{
			SType = StructureType.BufferCreateInfo,
			Size = (ulong)capacity * (ulong)ElementSize,
			Usage = _usage,
			SharingMode = SharingMode.Exclusive
		};

		var allocationInfo = _mapped
			? new AllocationCreateInfo
			{
				HostAccess = HostAccess.SequentialWrite,
				FlagsRequired = MemoryPropertyFlags.HostCoherentBit
			}
			: new AllocationCreateInfo
			{
				LocationPreference = LocationPreference.PreferDevice
			};

		_buffer = _context.BufferAllocator.CreateBuffer(
				createInfo,
				allocationInfo,
				name
			)
			?? throw new InvalidOperationException(
				$"Unable to allocate Vulkan buffer '{name}'."
			);

		_capacity = capacity;

		if (_mapped)
		{
			_mappedPointer = (T*)_buffer.DeviceMemorySpot.MapMemory(
				_context.Vk,
				_context.Device
			);
		}
	}


	private void Release()
	{
		if (_buffer == null) return;

		if (_mapped && _mappedPointer != null)
		{
			_buffer.DeviceMemorySpot.UnmapMemory(_context.Vk, _context.Device);
			_mappedPointer = null;
		}

		_context.BufferAllocator.FreeBuffer(_buffer);
		_buffer = null;
		_capacity = 0;
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		Release();
	}
}

using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using NGame.Rendering.Vulkan.MemoryAllocations.Budgets;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class VkDeviceMemory(
	DeviceMemory deviceMemory,
	VkMemoryType vkMemoryType,
	ByteSize size,
	ByteSize alignment,
	MemoryRangeFinder memoryRangeFinder
)
{
	private readonly List<DeviceMemorySpot> _deviceMemorySpots = [];
	private readonly object _lock = new();
	private readonly HashSet<object> _claimants = [];
	private nint _pointer;


	public DeviceMemory DeviceMemory { get; } = deviceMemory;
	public VkMemoryType VkMemoryType { get; } = vkMemoryType;
	public ByteSize Size { get; } = size;
	public ByteSize Alignment { get; } = alignment;


	public bool GetHasAnySpaceReserved()
	{
		lock (_lock)
		{
			return _deviceMemorySpots.Count != 0;
		}
	}


	public ByteSize GetRemainingSpace()
	{
		lock (_lock)
		{
			return Size - _deviceMemorySpots.Sum(x => x.AllocationSize);
		}
	}


	public DeviceMemorySnapshot GetSnapshot()
	{
		lock (_lock)
		{
			return new DeviceMemorySnapshot(
				VkMemoryType,
				Size,
				_deviceMemorySpots
					.Select(spot => spot.GetSnapshot())
					.ToList()
			);
		}
	}


	public DeviceMemorySpot? ReserveSpot(
		string name,
		MemoryRequirements memoryRequirements,
		MemorySpotType memorySpotType
	)
	{
		lock (_lock)
		{
			var alignment =
				ByteSize.Max(
					memoryRequirements.Alignment,
					ByteSize.Max(Alignment, VkMemoryType.MinAlignment)
				);

			var availableSpot = memoryRangeFinder
				.FindUnoccupiedRange(
					_deviceMemorySpots,
					memoryRequirements.Size,
					alignment,
					Size,
					memorySpotType.IsLinear()
				);

			if (availableSpot == null) return null;


			var deviceMemorySpot = new DeviceMemorySpot(
				name,
				this,
				availableSpot.Value,
				memoryRequirements.Size,
				memorySpotType
			);

			_deviceMemorySpots.Add(deviceMemorySpot);

			return deviceMemorySpot;
		}
	}


	public void Free(DeviceMemorySpot deviceMemorySpot)
	{
		lock (_lock)
		{
			_deviceMemorySpots.Remove(deviceMemorySpot);
		}
	}

	// TODO map on creation, unmap on destruction
	public unsafe nint MapMemory(Vk vk, VkDevice vkDevice, object claimant)
	{
		lock (_lock)
		{
			_claimants.Add(claimant);
			if (_claimants.Count > 1) return _pointer;


			void* pointer = null;
			vk.MapMemory(
					vkDevice,
					DeviceMemory,
					0ul,
					Size.InByte,
					MemoryMapFlags.None,
					&pointer
				)
				.EnsureSuccess();

			_pointer = (nint)pointer!;
			return _pointer;
		}
	}


	public void UnmapMemory(Vk vk, VkDevice vkDevice, object claimant)
	{
		lock (_lock)
		{
			_claimants.Remove(claimant);
			if (_claimants.Count > 0) return;

			vk.UnmapMemory(vkDevice, DeviceMemory);
			_pointer = nint.Zero;
		}
	}
}


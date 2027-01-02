using Microsoft.Extensions.Logging;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using NGame.Rendering.Vulkan.MemoryAllocations.Budgets;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class HeapMemoryAllocator(
	ILogger logger,
	Vk vk,
	VkDevice vkDevice,
	VkMemoryHeap vkMemoryHeap,
	BudgetExtensionInfoProvider budgetExtensionInfoProvider,
	MemoryRangeFinder memoryRangeFinder
)
{
	private readonly List<VkDeviceMemory> _deviceMemories = [];
	private readonly object _lock = new();

	public VkMemoryHeap VkMemoryHeap => vkMemoryHeap;


	public unsafe void FreeMemorySpot(DeviceMemorySpot deviceMemorySpot)
	{
		lock (_lock)
		{
			var vkDeviceMemory = deviceMemorySpot.VkDeviceMemory;
			vkDeviceMemory.Free(deviceMemorySpot);

			if (vkDeviceMemory.GetHasAnySpaceReserved()) return;

			_deviceMemories.Remove(vkDeviceMemory);
			vk.FreeMemory(vkDevice, vkDeviceMemory.DeviceMemory, null);
		}
	}


	public HeapBudgetSnapshot GetHeapBudgetSnapshot()
	{
		lock (_lock)
		{
			var heapBudgetProperties = budgetExtensionInfoProvider
				.GetHeapBudgetProperties(VkMemoryHeap);

			return new HeapBudgetSnapshot(
				VkMemoryHeap,
				heapBudgetProperties,
				_deviceMemories
					.Select(x => x.GetSnapshot())
					.ToList()
			);
		}
	}


	public DeviceMemorySpot? GetDeviceMemorySpot(
		string name,
		VkMemoryType vkMemoryType,
		MemoryRequirements memoryRequirements,
		MemorySpotType memorySpotType
	)
	{
		lock (_lock)
		{
			return GetAlreadyAllocatedSpot(name, vkMemoryType, memoryRequirements,
					   memorySpotType)
				   ?? AllocateDeviceMemory(vkMemoryType, memoryRequirements)
					   ?.ReserveSpot(name, memoryRequirements, memorySpotType);
		}
	}


	private DeviceMemorySpot? GetAlreadyAllocatedSpot(
		string name,
		VkMemoryType vkMemoryType,
		MemoryRequirements memoryRequirements,
		MemorySpotType memorySpotType
	) =>
		_deviceMemories
			.Where(vkDeviceMemory => vkDeviceMemory.VkMemoryType == vkMemoryType)
			.OrderBy(vkDeviceMemory => vkDeviceMemory.GetRemainingSpace())
			.Select(x => x.ReserveSpot(name, memoryRequirements, memorySpotType))
			.FirstOrDefault(x => x != null);


	private unsafe VkDeviceMemory? AllocateDeviceMemory(
		VkMemoryType vkMemoryType,
		MemoryRequirements memoryRequirements
	)
	{
		var size = memoryRequirements.Size;
		var alignment = memoryRequirements.Alignment;


		if (ulong.IsPow2(alignment) == false)
		{
			logger.LogWarning("Alignment {Alignment} is not a power of 2", alignment);
			return null;
		}

		if (size == 0)
		{
			logger.LogWarning("Size is 0");
			return null;
		}

		var preferredBlockSize = VkMemoryHeap.PreferredBlockSize;
		if (size > preferredBlockSize.InByte)
		{
			logger.LogWarning("Size is greater than preferred block size");
			return null;
		}

		var remainingHeapMemory = GetRemainingHeapMemory();
		if (size > remainingHeapMemory.InByte)
		{
			logger.LogWarning("Size is greater than remaining memory on heap");
			return null;
		}


		var maxExistingBlockSize =
			_deviceMemories
				.Where(x =>
					x.VkMemoryType == vkMemoryType &&
					x.Size <= preferredBlockSize
				)
				.Select(x => x.Size.InByte)
				.OrderDescending()
				.FirstOrDefault();


		var sizeQueue = new Queue<ulong>();
		sizeQueue.Enqueue(preferredBlockSize.InByte);
		sizeQueue.Enqueue(preferredBlockSize.InByte / 2);
		sizeQueue.Enqueue(preferredBlockSize.InByte / 4);
		sizeQueue.Enqueue(preferredBlockSize.InByte / 8);


		while (sizeQueue.TryDequeue(out var currentSize))
		{
			if (currentSize < size) break;

			var theNextSizeWouldStillBePlenty =
				sizeQueue.TryPeek(out var nextSize) &&
				nextSize > maxExistingBlockSize &&
				nextSize >= size * 2;

			if (theNextSizeWouldStillBePlenty) continue;


			var memoryAllocateInfo =
				new MemoryAllocateInfo
				{
					SType = StructureType.MemoryAllocateInfo,
					AllocationSize = currentSize,
					MemoryTypeIndex = (uint)vkMemoryType.Index
				};

			var result = vk.AllocateMemory(
				vkDevice,
				in memoryAllocateInfo,
				null,
				out var deviceMemory
			);

			if (result != Result.Success) continue;


			var vkDeviceMemory = new VkDeviceMemory(
				deviceMemory,
				vkMemoryType,
				currentSize,
				ByteSize.Max(alignment, vkMemoryType.MinAlignment),
				memoryRangeFinder
			);

			_deviceMemories.Add(vkDeviceMemory);

			return vkDeviceMemory;
		}


		logger.LogWarning("Failed to allocate memory for type {Type}",
			vkMemoryType.Index);
		return null;
	}


	private ByteSize GetRemainingHeapMemory() =>
		budgetExtensionInfoProvider
			.GetHeapBudgetProperties(VkMemoryHeap)
			?.Remaining
		??
		VkMemoryHeap.MemoryHeap.Size * 8 / 10 -
		_deviceMemories.Sum(x => x.Size);
}


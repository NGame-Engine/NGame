using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class MemorySpotAllocator(
	ILogger<MemorySpotAllocator> logger,
	IOptions<MemoryAllocatorOptions> smaOptions,
	DeviceMemoryInfo deviceMemoryInfo,
	IMemoryPreferenceFinder memoryPreferenceFinder,
	HeapMemoryRepository heapMemoryRepository
)
{
	public DeviceMemorySpot? GetDeviceMemorySpot(
		string name,
		AllocationCreateInfo allocationCreateInfo,
		AllocationRequirements allocationRequirements,
		bool isOnlyForTransfer,
		MemorySpotType memorySpotType
	)
	{
		if (allocationCreateInfo.HostAccessAllowTransferInstead &&
			allocationCreateInfo.HostAccess == HostAccess.None)
		{
			logger.LogWarning("Specifying HostAccessAllowTransferInstead requires HostAccess other than None");
			return null;
		}

		var createInfoCopy = allocationCreateInfo.Copy();

		if (allocationRequirements.RequiresDedicatedAllocation || createInfoCopy.LazilyAllocated)
		{
			createInfoCopy.IsDedicatedMemory = true;
		}

		if (createInfoCopy.IsDedicatedMemory && createInfoCopy.NeverAllocate)
		{
			logger.LogWarning("Specifying dedicated memory which is never allocated");
		}

		var memoryPreferences = memoryPreferenceFinder.FindMemoryPreferences(
			createInfoCopy, isOnlyForTransfer
		);

		var deviceMemorySpot =
			deviceMemoryInfo
				.MemoryTypes
				.OrderBy(memoryPreferences.CountUndesiredFlags)
				.Select(vkMemoryType =>
					GetDeviceMemorySpotForMemoryType(
						name,
						vkMemoryType,
						createInfoCopy,
						allocationRequirements,
						memoryPreferences,
						memorySpotType
					)
				)
				.FirstOrDefault(x => x != null);

		if (deviceMemorySpot == null)
		{
			logger.LogWarning("Failed to allocate memory");
			return null;
		}

		return deviceMemorySpot;
	}


	private DeviceMemorySpot? GetDeviceMemorySpotForMemoryType(
		string name,
		VkMemoryType vkMemoryType,
		AllocationCreateInfo allocationCreateInfo,
		AllocationRequirements allocationRequirements,
		MemoryPreferences memoryPreferences,
		MemorySpotType memorySpotType
	)
	{
		if (allocationRequirements.RequiresDedicatedAllocation)
		{
			throw new NotSupportedException("Dedicated memory is not supported");
		}

		var memoryRequirements = allocationRequirements.MemoryRequirements;

		var memoryTypeIsAcceptable =
			vkMemoryType.IsAcceptedBy(memoryRequirements) &&
			allocationCreateInfo.MemoryTypeFilter.Accepts(vkMemoryType.Index) &&
			vkMemoryType.HasFlag(memoryPreferences.RequiredFlags) &&
			(
				smaOptions.Value.CanUseAmdDeviceCoherent ||
				vkMemoryType.HasFlag(MemoryPropertyFlags.DeviceCoherentBitAmd) == false
			);

		if (memoryTypeIsAcceptable == false) return null;


		var preferredBlockSize = vkMemoryType.MemoryHeap.PreferredBlockSize.InByte;
		if (memoryRequirements.Size > preferredBlockSize)
		{
			logger.LogWarning("Memory requirements size is greater than preferred block size");
			return null;
		}

		return heapMemoryRepository.CreateDeviceMemorySpot(
			name,
			vkMemoryType,
			memoryRequirements,
			memorySpotType
		);
	}


	public void FreeMemorySpot(DeviceMemorySpot deviceMemorySpot)
	{
		heapMemoryRepository.FreeMemorySpot(deviceMemorySpot);
	}
}


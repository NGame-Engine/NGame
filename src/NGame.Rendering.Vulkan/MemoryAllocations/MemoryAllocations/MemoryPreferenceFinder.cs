using NGame.Rendering.Vulkan.Devices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class MemoryPreferenceFinderFactory(VkPhysicalDevice vkPhysicalDevice)
{
	public IMemoryPreferenceFinder Create()
	{
		var deviceType = vkPhysicalDevice.Properties.DeviceType;
		var isIntegratedGpu = deviceType == PhysicalDeviceType.IntegratedGpu;
		return new MemoryPreferenceFinder(isIntegratedGpu);
	}
}



public interface IMemoryPreferenceFinder
{
	MemoryPreferences FindMemoryPreferences(
		AllocationCreateInfo allocationCreateInfo,
		bool isOnlyForTransfer
	);
}



public class MemoryPreferenceFinder(
	bool isIntegratedGpu
) : IMemoryPreferenceFinder
{
	public MemoryPreferences FindMemoryPreferences(
		AllocationCreateInfo allocationCreateInfo,
		bool isOnlyForTransfer
	)
	{
		if (allocationCreateInfo.IsDedicatedMemory ||
			allocationCreateInfo.LazilyAllocated ||
			allocationCreateInfo.NeverAllocate)
		{
			throw new NotSupportedException();
		}

		var requiredFlags = allocationCreateInfo.FlagsRequired;
		var preferOnFlags = allocationCreateInfo.FlagsPreferredOn;
		var preferOffFlags = allocationCreateInfo.FlagsPreferredOff;

		var builder = new MemoryPreferencesBuilder(requiredFlags, preferOnFlags, preferOffFlags);


		var explicitlyRequestedFlags = requiredFlags | preferOnFlags;

		var hasDeviceCoherentFlags =
			explicitlyRequestedFlags.HasFlag(MemoryPropertyFlags.DeviceCoherentBitAmd) ||
			explicitlyRequestedFlags.HasFlag(MemoryPropertyFlags.DeviceUncachedBitAmd);

		if (hasDeviceCoherentFlags == false)
		{
			builder.PreferFlagsOff(MemoryPropertyFlags.DeviceUncachedBitAmd);
		}

		return
			ApplyFlagsForHostAccess(builder, allocationCreateInfo, isOnlyForTransfer)
				.Build();
	}


	private MemoryPreferencesBuilder ApplyFlagsForHostAccess(
		MemoryPreferencesBuilder builder,
		AllocationCreateInfo allocationCreateInfo,
		bool isOnlyForTransfer
	)
	{
		var locationPreference = allocationCreateInfo.LocationPreference;

		if (allocationCreateInfo.HostAccess == HostAccess.None)
		{
			return locationPreference == LocationPreference.PreferHost
				? builder.PreferFlagsOff(MemoryPropertyFlags.DeviceLocalBit)
				: builder.PreferFlagsOn(MemoryPropertyFlags.DeviceLocalBit);
		}


		var isTransferOnlyOnDedicatedGpu =
			isIntegratedGpu == false &&
			isOnlyForTransfer &&
			allocationCreateInfo.HostAccessAllowTransferInstead &&
			locationPreference != LocationPreference.PreferHost;

		if (allocationCreateInfo.HostAccess == HostAccess.Random)
		{
			builder.PreferFlagsOn(MemoryPropertyFlags.HostCachedBit);

			return isTransferOnlyOnDedicatedGpu
				? builder.PreferFlagsOn(MemoryPropertyFlags.DeviceLocalBit)
				: builder.RequireFlags(MemoryPropertyFlags.HostVisibleBit);
		}


		builder.PreferFlagsOff(MemoryPropertyFlags.HostCachedBit);

		if (isTransferOnlyOnDedicatedGpu)
		{
			return builder.PreferFlagsOn(MemoryPropertyFlags.DeviceLocalBit | MemoryPropertyFlags.HostVisibleBit);
		}


		builder.RequireFlags(MemoryPropertyFlags.HostVisibleBit);

		if (isOnlyForTransfer)
		{
			return locationPreference == LocationPreference.PreferHost
				? builder.PreferFlagsOff(MemoryPropertyFlags.DeviceLocalBit)
				: builder.PreferFlagsOn(MemoryPropertyFlags.DeviceLocalBit);
		}

		return locationPreference == LocationPreference.PreferDevice
			? builder.PreferFlagsOn(MemoryPropertyFlags.DeviceLocalBit)
			: builder.PreferFlagsOff(MemoryPropertyFlags.DeviceLocalBit);
	}
}


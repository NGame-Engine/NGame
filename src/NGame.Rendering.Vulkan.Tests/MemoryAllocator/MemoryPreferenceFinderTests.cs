using AwesomeAssertions;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Tests.MemoryAllocator;



public class MemoryPreferenceFinderTests
{
	[Fact]
	public void FindMemoryPreferences_DeviceCoherentNotRequested_DeviceUncachedBitAmdIsPreferredFalse()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);
		var allocationCreateInfo = new AllocationCreateInfo();


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, false);


		// Assert
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceUncachedBitAmd);
	}


	[Fact]
	public void FindMemoryPreferences_DeviceCoherentRequested()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);
		var allocationCreateInfo = new AllocationCreateInfo
		{
			FlagsPreferredOn = MemoryPropertyFlags.DeviceCoherentBitAmd
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, false);


		// Assert
		memoryPreferences.NotPreferredFlags.Should().NotHaveFlag(MemoryPropertyFlags.DeviceUncachedBitAmd);
	}


	[Fact]
	public void FindMemoryPreferences_NoHostAccessPreferHost_PrefersNotDeviceLocal()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			HostAccess = HostAccess.None,
			LocationPreference = LocationPreference.PreferHost
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, false);


		// Assert
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
	}


	[Fact]
	public void FindMemoryPreferences_NoHostAccessPreferDevice_PrefersDeviceLocal()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			HostAccess = HostAccess.None,
			LocationPreference = LocationPreference.PreferDevice
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, false);


		// Assert
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
	}


	[Fact]
	public void FindMemoryPreferences_NoHostAccessPreferNone_PrefersDeviceLocal()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			HostAccess = HostAccess.None,
			LocationPreference = LocationPreference.None
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, false);


		// Assert
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
	}


	[Fact]
	public void FindMemoryPreferences_RandomHostAccessAndDedicatedGpu_PrefersHostCachedAndDeviceLocal()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(false);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			HostAccess = HostAccess.Random,
			HostAccessAllowTransferInstead = true
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, true);


		// Assert
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.HostCachedBit);
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
	}


	[Fact]
	public void FindMemoryPreferences_RandomHostAccessAndIntegratedGpu_PrefersHostCachedRequiresHostVisible()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			HostAccess = HostAccess.Random
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, false);


		// Assert
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.HostCachedBit);
		memoryPreferences.RequiredFlags.Should().HaveFlag(MemoryPropertyFlags.HostVisibleBit);
	}


	[Fact]
	public void
		FindMemoryPreferences_SequentialHostAccessAndDedicatedGpu_PreferDeviceLocalAndHostVisibleAndNotHostCached()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(false);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			HostAccess = HostAccess.SequentialWrite,
			HostAccessAllowTransferInstead = true
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, true);


		// Assert
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.HostCachedBit);
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.HostVisibleBit);
	}


	[Fact]
	public void
		FindMemoryPreferences_SequentialHostAccessAndIntegratedGpuAndIsOnlyForTransferAndPreferHost_PreferDeviceLocalAndHostVisibleAndNotHostCached()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			LocationPreference = LocationPreference.PreferHost,
			HostAccess = HostAccess.SequentialWrite
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, true);


		// Assert
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.HostCachedBit);
		memoryPreferences.RequiredFlags.Should().HaveFlag(MemoryPropertyFlags.HostVisibleBit);
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
	}


	[Fact]
	public void
		FindMemoryPreferences_SequentialHostAccessAndIntegratedGpuAndIsOnlyForTransferAndDoNotPreferHost_PreferDeviceLocalAndHostVisibleAndNotHostCached()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			HostAccess = HostAccess.SequentialWrite
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, true);


		// Assert
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.HostCachedBit);
		memoryPreferences.RequiredFlags.Should().HaveFlag(MemoryPropertyFlags.HostVisibleBit);
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
	}


	[Fact]
	public void FindMemoryPreferences_SequentialHostAccessAndIntegratedGpuAndPreferDevice()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			LocationPreference = LocationPreference.PreferDevice,
			HostAccess = HostAccess.SequentialWrite
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, false);


		// Assert
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.HostCachedBit);
		memoryPreferences.RequiredFlags.Should().HaveFlag(MemoryPropertyFlags.HostVisibleBit);
		memoryPreferences.PreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
	}


	[Fact]
	public void FindMemoryPreferences_SequentialHostAccessAndIntegratedGpuAndDoNotPreferDevice()
	{
		// Arrange
		var finder = new MemoryPreferenceFinder(true);

		var allocationCreateInfo = new AllocationCreateInfo
		{
			HostAccess = HostAccess.SequentialWrite
		};


		// Act
		var memoryPreferences = finder.FindMemoryPreferences(allocationCreateInfo, false);


		// Assert
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.HostCachedBit);
		memoryPreferences.RequiredFlags.Should().HaveFlag(MemoryPropertyFlags.HostVisibleBit);
		memoryPreferences.NotPreferredFlags.Should().HaveFlag(MemoryPropertyFlags.DeviceLocalBit);
	}
}


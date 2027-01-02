using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public enum LocationPreference
{
	None,
	PreferDevice,
	PreferHost
}



public enum HostAccess
{
	None,
	SequentialWrite,
	Random
}



public readonly struct MemoryTypeFilter(uint memoryTypeBits)
{
	public uint MemoryTypeBits { get; } = memoryTypeBits;


	public bool Accepts(int memoryTypeIndex) =>
		(MemoryTypeBits & (1 << memoryTypeIndex)) != 0;
}



public class AllocationCreateInfo
{
	public LocationPreference LocationPreference { get; set; } = LocationPreference.None;

	public MemoryTypeFilter MemoryTypeFilter { get; set; } = new(~0u);

	public MemoryPropertyFlags FlagsRequired { get; set; } = MemoryPropertyFlags.None;
	public MemoryPropertyFlags FlagsPreferredOn { get; set; } = MemoryPropertyFlags.None;
	public MemoryPropertyFlags FlagsPreferredOff { get; set; } = MemoryPropertyFlags.None;

	public HostAccess HostAccess { get; set; } = HostAccess.None;
	public bool HostAccessAllowTransferInstead { get; set; }
	public bool IsDedicatedMemory { get; set; }
	public bool LazilyAllocated { get; set; }
	public bool NeverAllocate { get; set; }


	public AllocationCreateInfo Copy() =>
		new()
		{
			LocationPreference = LocationPreference,
			MemoryTypeFilter = MemoryTypeFilter,
			FlagsRequired = FlagsRequired,
			FlagsPreferredOn = FlagsPreferredOn,
			FlagsPreferredOff = FlagsPreferredOff,
			HostAccess = HostAccess,
			HostAccessAllowTransferInstead = HostAccessAllowTransferInstead,
			LazilyAllocated = LazilyAllocated,
			IsDedicatedMemory = IsDedicatedMemory,
			NeverAllocate = NeverAllocate
		};
}


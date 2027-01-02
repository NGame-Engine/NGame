using System.Collections;
using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class MemoryPreferences(
	MemoryPropertyFlags requiredFlags,
	MemoryPropertyFlags preferredFlags,
	MemoryPropertyFlags notPreferredFlags
)
{
	public MemoryPropertyFlags RequiredFlags { get; } = requiredFlags;
	public MemoryPropertyFlags PreferredFlags { get; } = preferredFlags;
	public MemoryPropertyFlags NotPreferredFlags { get; } = notPreferredFlags;


	public int CountUndesiredFlags(VkMemoryType vkMemoryType)
	{
		var flags = vkMemoryType.MemoryType.PropertyFlags;

		var preferredTrueButAreFalseCount =
			new BitArray([(int)(PreferredFlags & ~flags)])
				.OfType<bool>()
				.Count(x => x);

		var preferredFalseButAreTrueCount =
			new BitArray([(int)(NotPreferredFlags & flags)])
				.OfType<bool>()
				.Count(x => x);

		return preferredTrueButAreFalseCount + preferredFalseButAreTrueCount;
	}
}


using Microsoft.Extensions.Options;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.MemoryAllocations;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices.MemoryInfos;



public class DeviceMemoryInfoFactory(
	IOptions<MemoryAllocatorOptions> smaOptions,
	Vk vk,
	VkPhysicalDevice vkPhysicalDevice
)
{
	public DeviceMemoryInfo Create()
	{
		vk.GetPhysicalDeviceMemoryProperties(
			vkPhysicalDevice,
			out PhysicalDeviceMemoryProperties physicalDeviceMemoryProperties);

		var memoryHeaps =
			EnumerateMemoryHeaps(physicalDeviceMemoryProperties)
				.Select(CreateVkMemoryHeap)
				.ToList();

		var memoryTypes =
			EnumerateMemoryTypes(physicalDeviceMemoryProperties)
				.Select((type, index) => CreateVkMemoryType(type, index, memoryHeaps))
				.ToList();

		return new DeviceMemoryInfo(memoryHeaps, memoryTypes);
	}


	private static IEnumerable<MemoryHeap> EnumerateMemoryHeaps(
		PhysicalDeviceMemoryProperties physicalDeviceMemoryProperties
	)
	{
		for (int i = 0; i < physicalDeviceMemoryProperties.MemoryHeapCount; i++)
		{
			yield return physicalDeviceMemoryProperties.MemoryHeaps[i];
		}
	}


	private VkMemoryHeap CreateVkMemoryHeap(MemoryHeap heap, int index)
	{
		var heapSize = heap.Size;
		var isSmallHeap = heapSize <= smaOptions.Value.SmallHeapMaxSize.InByte;

		var roughPreferredBlockSize =
			isSmallHeap
				? heapSize / 8
				: smaOptions.Value.DefaultLargeHeapBlockSize.InByte;

		var preferredBlockSizeInByte =
			MathHelper.AlignUp(roughPreferredBlockSize, 32);

		var preferredBlockSize = ByteSize.FromByte(preferredBlockSizeInByte);

		return new VkMemoryHeap(
			index,
			heap,
			preferredBlockSize
		);
	}


	private static IEnumerable<MemoryType> EnumerateMemoryTypes(
		PhysicalDeviceMemoryProperties physicalDeviceMemoryProperties
	)
	{
		for (int i = 0; i < physicalDeviceMemoryProperties.MemoryTypeCount; i++)
		{
			yield return physicalDeviceMemoryProperties.MemoryTypes[i];
		}
	}


	private VkMemoryType CreateVkMemoryType(MemoryType type, int index, List<VkMemoryHeap> memoryHeaps)
	{
		var isNonCoherent =
			type.PropertyFlags.HasFlag(MemoryPropertyFlags.HostVisibleBit) &&
			type.PropertyFlags.HasFlag(MemoryPropertyFlags.HostCoherentBit) == false;


		var minAlignmentLong =
			isNonCoherent
				? Math.Max(
					smaOptions.Value.MinAlignment.InByte,
					vkPhysicalDevice.Properties.Limits.NonCoherentAtomSize
				)
				: smaOptions.Value.MinAlignment.InByte;

		var minAlignment = ByteSize.FromByte(minAlignmentLong);

		return new VkMemoryType(
			index,
			type,
			memoryHeaps[(int)type.HeapIndex],
			isNonCoherent,
			minAlignment
		);
	}
}


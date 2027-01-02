using System.Runtime.CompilerServices;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Base;



public static class PhysicalDeviceLimitsExtensions
{
	private const int GlslBufferAlignment = 16;


	public static int GetUniformBufferAlignedSize<TObject>(
		this PhysicalDeviceLimits physicalDeviceLimits
	) where TObject : unmanaged
	{
		var gpuAlignment = Math.Max(
			GlslBufferAlignment,
			(int)physicalDeviceLimits.MinUniformBufferOffsetAlignment
		);

		var bytesPerObject = Unsafe.SizeOf<TObject>();
		var amountOfBlocks = (int)float.Ceiling(bytesPerObject / (float)gpuAlignment);
		return amountOfBlocks * gpuAlignment;
	}


	public static int GetStorageBufferAlignedSize<TObject>(
		this PhysicalDeviceLimits physicalDeviceLimits
	) where TObject : unmanaged
	{
		var gpuAlignment = Math.Max(
			GlslBufferAlignment,
			(int)physicalDeviceLimits.MinStorageBufferOffsetAlignment
		);

		var bytesPerObject = Unsafe.SizeOf<TObject>();
		var amountOfBlocks = (int)float.Ceiling(bytesPerObject / (float)gpuAlignment);
		return amountOfBlocks * gpuAlignment;
	}


	public static ulong GetHostMappingAlignedSize(
		this PhysicalDeviceLimits physicalDeviceLimits,
		ulong size
	)
	{
		var cpuAlignment = Math.Max(
			physicalDeviceLimits.MinMemoryMapAlignment,
			physicalDeviceLimits.NonCoherentAtomSize
		);

		var amountOfAlignments = float.Ceiling(size / (float)cpuAlignment);
		return (ulong)amountOfAlignments * cpuAlignment;
	}
}


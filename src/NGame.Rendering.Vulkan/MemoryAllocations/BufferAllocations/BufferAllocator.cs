using Microsoft.Extensions.Logging;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;



public class BufferAllocator(
	ILogger<BufferAllocator> logger,
	Vk vk,
	VkDevice vkDevice,
	VkPhysicalDevice vkPhysicalDevice,
	BufferExtensionAdapter bufferExtensionAdapter,
	BufferDeviceAddressExt bufferDeviceAddressExt,
	MemorySpotAllocator memorySpotAllocator
)
{
	private static int _idCounter;


	public unsafe VkBuffer? CreateBuffer(
		BufferCreateInfo bufferCreateInfo,
		AllocationCreateInfo allocationCreateInfo,
		string? name = null
	)
	{
		if (bufferCreateInfo.Size == 0)
		{
			throw new InvalidOperationException();
		}

		var bufferUsageFlags = bufferExtensionAdapter.GetBufferUsageFlags(bufferCreateInfo);
		if (bufferUsageFlags == BufferUsageFlags.None)
		{
			throw new InvalidOperationException();
		}


		if (bufferDeviceAddressExt.Validate(bufferCreateInfo.Usage) == false)
		{
			return null;
		}


		if (allocationCreateInfo.HostAccess != HostAccess.None)
		{
			bufferCreateInfo.Size =
				vkPhysicalDevice
					.Properties
					.Limits
					.GetHostMappingAlignedSize(bufferCreateInfo.Size);
		}


		var result = vk.CreateBuffer(
			vkDevice,
			in bufferCreateInfo,
			null,
			out var buffer
		);

		if (result != Result.Success) return null;


		var allocationRequirements = bufferExtensionAdapter.GetBufferMemoryRequirements(buffer);

		var transferFlags = BufferUsageFlags.TransferDstBit | BufferUsageFlags.TransferSrcBit;
		var isOnlyForTransfer = (bufferUsageFlags & ~transferFlags) == 0;


		var deviceMemorySpot = memorySpotAllocator.GetDeviceMemorySpot(
			name ?? $"Unnamed buffer #{Interlocked.Increment(ref _idCounter)}",
			allocationCreateInfo,
			allocationRequirements,
			isOnlyForTransfer,
			bufferUsageFlags.GetMemorySpotType()
		);

		if (deviceMemorySpot == null)
		{
			vk.DestroyBuffer(vkDevice, buffer, null);
			logger.LogWarning("Failed to allocate memory");
			return null;
		}


		var deviceMemory = deviceMemorySpot.VkDeviceMemory.DeviceMemory;
		var offset = deviceMemorySpot.Offset;
		result = vk.BindBufferMemory(vkDevice, buffer, deviceMemory, offset.InByte);

		if (result == Result.Success)
		{
			return new VkBuffer(buffer, deviceMemorySpot, bufferCreateInfo.Size);
		}

		vk.DestroyBuffer(vkDevice, buffer, null);
		memorySpotAllocator.FreeMemorySpot(deviceMemorySpot);
		logger.LogWarning("Failed to bind buffer memory");
		return null;
	}


	public unsafe void FreeBuffer(VkBuffer vkBuffer)
	{
		vk.DestroyBuffer(vkDevice, vkBuffer.Buffer, null);
		memorySpotAllocator.FreeMemorySpot(vkBuffer.DeviceMemorySpot);
	}
}


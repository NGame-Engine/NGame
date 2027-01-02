using System.Runtime.CompilerServices;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;



public class MappedBufferAllocator(
	Vk vk,
	VkDevice vkDevice,
	VkPhysicalDevice vkPhysicalDevice,
	BufferAllocator bufferAllocator
)
{
	private static int _idCounter;


	public MappedBuffer<DrawIndexedIndirectCommand> AllocateIndexedIndirectCommandBuffer(
		int capacity = 100
	)
	{
		var bytesPerObject = Unsafe.SizeOf<DrawIndexedIndirectCommand>();

		var vkBuffer =
			bufferAllocator
				.CreateBuffer(
					new BufferCreateInfo
					{
						SType = StructureType.BufferCreateInfo,
						Size = (ulong)capacity * (uint)bytesPerObject,
						Usage =
							BufferUsageFlags.StorageBufferBit |
							BufferUsageFlags.IndirectBufferBit
					},
					new AllocationCreateInfo
					{
						HostAccess = HostAccess.Random
					},
					$"Indirect command buffer #{Interlocked.Increment(ref _idCounter)}"
				)
			?? throw new InvalidOperationException();

		var pointer = vkBuffer.DeviceMemorySpot.MapMemory(vk, vkDevice);


		return new MappedBuffer<DrawIndexedIndirectCommand>(
			vkBuffer,
			bytesPerObject,
			capacity,
			pointer
		);
	}


	public MappedBuffer<TObject> AllocateUniformBuffer<TObject>(
		int capacity = 100
	) where TObject : unmanaged
	{
		var physicalDeviceLimits = vkPhysicalDevice.Properties.Limits;

		var bytesPerObject = physicalDeviceLimits
			.GetUniformBufferAlignedSize<TObject>();


		var vkBuffer =
			bufferAllocator
				.CreateBuffer(
					new BufferCreateInfo
					{
						SType = StructureType.BufferCreateInfo,
						Size = (ulong)capacity * (uint)bytesPerObject,
						Usage = BufferUsageFlags.UniformBufferBit
					},
					new AllocationCreateInfo
					{
						HostAccess = HostAccess.Random
					},
					$"Uniform buffer #{Interlocked.Increment(ref _idCounter)}"
				)
			?? throw new InvalidOperationException();

		var pointer = vkBuffer.DeviceMemorySpot.MapMemory(vk, vkDevice);


		return new MappedBuffer<TObject>(
			vkBuffer,
			bytesPerObject,
			capacity,
			pointer
		);
	}


	public MappedBuffer<TObject> AllocateStorageBuffer<TObject>(
		int capacity = 100
	) where TObject : unmanaged
	{
		var physicalDeviceLimits = vkPhysicalDevice.Properties.Limits;

		var bytesPerObject = physicalDeviceLimits
			.GetStorageBufferAlignedSize<TObject>();

		var vkBuffer =
			bufferAllocator
				.CreateBuffer(
					new BufferCreateInfo
					{
						SType = StructureType.BufferCreateInfo,
						Size = (ulong)capacity * (uint)bytesPerObject,
						Usage = BufferUsageFlags.StorageBufferBit
					},
					new AllocationCreateInfo
					{
						HostAccess = HostAccess.Random
					},
					$"Storage buffer #{Interlocked.Increment(ref _idCounter)}"
				)
			?? throw new InvalidOperationException();

		var pointer = vkBuffer.DeviceMemorySpot.MapMemory(vk, vkDevice);


		return new MappedBuffer<TObject>(
			vkBuffer,
			bytesPerObject,
			capacity,
			pointer
		);
	}


	public void Destroy<TObject>(MappedBuffer<TObject> buffer)
		where TObject : unmanaged
	{
		buffer.VkBuffer.DeviceMemorySpot.UnmapMemory(vk, vkDevice);
		bufferAllocator.FreeBuffer(buffer.VkBuffer);
	}
}


using Microsoft.Extensions.Logging;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.ImageAllocations;



public class ImageAllocator(
	ILogger<ImageAllocator> logger,
	Vk vk,
	VkDevice vkDevice,
	ImageExtensionAdapter imageExtensionAdapter,
	MemorySpotAllocator memorySpotAllocator
)
{
	private static int _idCounter;


	public unsafe VkImageSampler CreateVkImageSampler(
		VkImage vkImage,
		SamplerCreateInfo samplerCreateInfo,
		ImageAspectFlags imageAspectFlags
	)
	{
		var imageViewCreateInfo =
			new ImageViewCreateInfo
			{
				SType = StructureType.ImageViewCreateInfo,
				Image = vkImage.Image,
				ViewType = ImageViewType.Type2D,
				Format = vkImage.Format,
				SubresourceRange =
				{
					AspectMask = imageAspectFlags,
					BaseMipLevel = 0,
					LevelCount = vkImage.MipLevels,
					BaseArrayLayer = 0,
					LayerCount = 1
				}
			};

		vk
			.CreateImageView(
				vkDevice,
				in imageViewCreateInfo,
				null,
				out ImageView imageView
			)
			.EnsureSuccess();


		vk
			.CreateSampler(
				vkDevice,
				in samplerCreateInfo,
				null,
				out var sampler
			)
			.EnsureSuccess();

		return new VkImageSampler(vkImage, imageView, sampler);
	}


	public unsafe void FreeVkImageSampler(VkImageSampler vkImageSampler)
	{
		vk.DestroySampler(vkDevice, vkImageSampler.Sampler, null);
		vk.DestroyImageView(vkDevice, vkImageSampler.ImageView, null);
		FreeImage(vkImageSampler.VkImage);
	}


	public unsafe VkImageView CreateVkImageView(
		VkImage vkImage,
		ImageAspectFlags imageAspectFlags
	)
	{
		var imageViewCreateInfo = new ImageViewCreateInfo
		{
			SType = StructureType.ImageViewCreateInfo,
			Image = vkImage.Image,
			ViewType = ImageViewType.Type2D,
			Format = vkImage.Format,
			SubresourceRange =
			{
				AspectMask = imageAspectFlags,
				BaseMipLevel = 0,
				LevelCount = vkImage.MipLevels,
				BaseArrayLayer = 0,
				LayerCount = 1
			}
		};

		vk
			.CreateImageView(
				vkDevice,
				in imageViewCreateInfo,
				null,
				out ImageView imageView
			)
			.EnsureSuccess();


		return new VkImageView(vkImage, imageView);
	}


	public unsafe void FreeVkImageView(VkImageView vkImageView)
	{
		vk.DestroyImageView(vkDevice, vkImageView.ImageView, null);
		FreeImage(vkImageView.VkImage);
	}


	public unsafe VkImage? CreateVkImage(
		ImageCreateInfo imageCreateInfo,
		AllocationCreateInfo allocationCreateInfo,
		string? name = null
	)
	{
		if (
			imageCreateInfo.Extent.Width < 1U ||
			imageCreateInfo.Extent.Height < 1U ||
			imageCreateInfo.Extent.Depth < 1U ||
			imageCreateInfo.MipLevels < 1U ||
			imageCreateInfo.ArrayLayers < 1U
		)
		{
			throw new InvalidOperationException("Invalid ImageCreateInfo");
		}

		vk
			.CreateImage(
				vkDevice,
				in imageCreateInfo,
				null,
				out var image
			)
			.EnsureSuccess();

		var allocationRequirements = imageExtensionAdapter
			.GetImageMemoryRequirements(image);

		var transferFlags =
			ImageUsageFlags.TransferDstBit | ImageUsageFlags.TransferSrcBit;
		var isOnlyForTransfer = (imageCreateInfo.Usage & ~transferFlags) == 0;

		var deviceMemorySpot = memorySpotAllocator.GetDeviceMemorySpot(
			name ?? $"Unnamed image #{Interlocked.Increment(ref _idCounter)}",
			allocationCreateInfo,
			allocationRequirements,
			isOnlyForTransfer,
			imageCreateInfo.GetMemorySpotType()
		);

		if (deviceMemorySpot == null)
		{
			vk.DestroyImage(vkDevice, image, null);
			logger.LogWarning("Failed to allocate memory");
			return null;
		}


		var result = vk.BindImageMemory(
			vkDevice,
			image,
			deviceMemorySpot.VkDeviceMemory.DeviceMemory,
			deviceMemorySpot.Offset.InByte
		);

		if (result == Result.Success)
		{
			return new VkImage(
				image,
				deviceMemorySpot,
				imageCreateInfo.Extent,
				imageCreateInfo.Format,
				imageCreateInfo.MipLevels
			);
		}

		memorySpotAllocator.FreeMemorySpot(deviceMemorySpot);
		vk.DestroyImage(vkDevice, image, null);
		logger.LogWarning("Failed to bind image memory");
		return null;
	}


	public unsafe void FreeImage(VkImage vkImage)
	{
		vk.DestroyImage(vkDevice, vkImage.Image, null);
		memorySpotAllocator.FreeMemorySpot(vkImage.DeviceMemorySpot);
	}
}


using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Engine;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace NGame.Rendering.Vulkan.Devices;



public class DefaultDeviceRater(
	ILogger<DefaultDeviceRater> logger,
	VulkanOptions vulkanOptions,
	Vk vk,
	KhrSurface khrSurface,
	VkSurfaceKhr vkSurfaceKhr
) : IDeviceRater
{
	public unsafe int? RatePhysicalDevice(VkPhysicalDevice vkPhysicalDevice)
	{
		var physicalDeviceProperties = vkPhysicalDevice.Properties;
		var name = Marshal.PtrToStringAnsi((nint)physicalDeviceProperties.DeviceName);


		var queueFamilies = vkPhysicalDevice.QueueFamilies;

		if (!queueFamilies.Any(x => x.HasGraphicsFlag))
		{
			logger.LogInformation("{Device} rejected: No graphics queue", name);
			return null;
		}

		if (!queueFamilies.Any(x => x.PresentingIsSupported))
		{
			logger.LogInformation("{Device} rejected: Presenting not supported", name);
			return null;
		}


		var missingExtensions =
			vulkanOptions
				.RequiredDeviceExtensions
				.Except(GetDeviceExtensions(vk, vkPhysicalDevice.PhysicalDevice))
				.ToList();

		if (missingExtensions.Count > 0)
		{
			logger.LogInformation(
				"{Device} rejected: Missing extensions {Extensions}",
				name,
				string.Join(", ", missingExtensions)
			);

			return null;
		}


		var surfaceFormats = khrSurface
			.GetSurfaceFormats(vkSurfaceKhr, vkPhysicalDevice);

		if (surfaceFormats.Length == 0)
		{
			logger.LogInformation("{Device} rejected: No surface formats", name);
			return null;
		}


		var presentModes = khrSurface
			.GetPresentModes(vkSurfaceKhr, vkPhysicalDevice);

		if (presentModes.Length == 0)
		{
			logger.LogInformation("{Device} rejected: No present modes", name);
			return null;
		}


		var rating = (int)physicalDeviceProperties.Limits.MaxImageDimension2D;

		if (physicalDeviceProperties.DeviceType == PhysicalDeviceType.DiscreteGpu)
		{
			rating += 1000;
		}

		return rating;
	}


	private static unsafe HashSet<string?> GetDeviceExtensions(
		Vk vk,
		PhysicalDevice physicalDevice
	)
	{
		uint extensionsCount = 0;
		vk.EnumerateDeviceExtensionProperties(
			physicalDevice,
			(byte*)null,
			ref extensionsCount,
			null
		);

		var availableExtensions = new ExtensionProperties[extensionsCount];
		fixed (ExtensionProperties* availableExtensionsPtr = availableExtensions)
		{
			vk.EnumerateDeviceExtensionProperties(
				physicalDevice,
				(byte*)null,
				ref extensionsCount,
				availableExtensionsPtr
			);
		}

		return
			availableExtensions
				.Select(extension =>
					Marshal.PtrToStringAnsi((nint)extension.ExtensionName)
				)
				.ToHashSet();
	}
}

using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Engine;
using NGame.Rendering.Vulkan.Engine.Queues;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices;



public class VkDeviceFactory(
	VulkanOptions vulkanOptions,
	Vk vk,
	VkPhysicalDevice vkPhysicalDevice,
	QueueFamilyConfiguration queueFamilyConfiguration
)
{
	public unsafe VkDevice Create()
	{
		var deviceQueueCreateInfos =
			queueFamilyConfiguration
				.GetAllFamilyIndices()
				.Select(queueFamilyIndex =>
					new DeviceQueueCreateInfo
					{
						SType = StructureType.DeviceQueueCreateInfo,
						QueueFamilyIndex = queueFamilyIndex,
						QueueCount = 1
					}
				)
				.ToArray();

		var deviceQueueCreateInfoSpan = new Span<DeviceQueueCreateInfo>(deviceQueueCreateInfos);

		float queuePriority = 1.0f;
		for (var index = 0; index < deviceQueueCreateInfoSpan.Length; index++)
		{
			deviceQueueCreateInfoSpan[index].PQueuePriorities = &queuePriority;
		}


		var requiredDeviceExtensions =
			vulkanOptions
				.RequiredDeviceExtensions
				.ToArray();


		var enabledFeatures = new PhysicalDeviceFeatures();

		var maxUsableSampleCount = GetMaxUsableSampleCount(vk, vkPhysicalDevice);

		fixed (DeviceQueueCreateInfo* queueCreateInfosPointer = deviceQueueCreateInfoSpan)
		{
			var createInfo = new DeviceCreateInfo
			{
				SType = StructureType.DeviceCreateInfo,

				QueueCreateInfoCount = (uint)deviceQueueCreateInfoSpan.Length,
				PQueueCreateInfos = queueCreateInfosPointer,

				PEnabledFeatures = &enabledFeatures,

				EnabledExtensionCount = (uint)requiredDeviceExtensions.Length,
				PpEnabledExtensionNames = (byte**)SilkMarshal.StringArrayToPtr(requiredDeviceExtensions),

				EnabledLayerCount =
					vulkanOptions.ValidationIsEnabled
						? (uint)vulkanOptions.ValidationLayers.Count
						: 0
			};

			if (vulkanOptions.ValidationIsEnabled)
			{
				createInfo.PpEnabledLayerNames =
					(byte**)SilkMarshal.StringArrayToPtr(
						vulkanOptions.ValidationLayers.ToArray()
					);
			}


			vk.CreateDevice(vkPhysicalDevice, in createInfo, null, out var device)
				.EnsureSuccess();


			if (vulkanOptions.ValidationIsEnabled)
			{
				SilkMarshal.Free((nint)createInfo.PpEnabledLayerNames);
			}

			SilkMarshal.Free((nint)createInfo.PpEnabledExtensionNames);

			return new VkDevice(vk, device, enabledFeatures, maxUsableSampleCount);
		}
	}


	public static SampleCountFlags GetMaxUsableSampleCount(
		Vk vk,
		PhysicalDevice physicalDevice
	)
	{
		vk.GetPhysicalDeviceProperties(physicalDevice, out var physicalDeviceProperties);
		var physicalDeviceLimits = physicalDeviceProperties.Limits;

		var sampleCountsAvailableForBothDepthAndColor =
			physicalDeviceLimits.FramebufferColorSampleCounts &
			physicalDeviceLimits.FramebufferDepthSampleCounts;


		return sampleCountsAvailableForBothDepthAndColor switch
		{
			var flags when flags.HasFlag(SampleCountFlags.Count64Bit) => SampleCountFlags.Count64Bit,
			var flags when flags.HasFlag(SampleCountFlags.Count32Bit) => SampleCountFlags.Count32Bit,
			var flags when flags.HasFlag(SampleCountFlags.Count16Bit) => SampleCountFlags.Count16Bit,
			var flags when flags.HasFlag(SampleCountFlags.Count8Bit) => SampleCountFlags.Count8Bit,
			var flags when flags.HasFlag(SampleCountFlags.Count4Bit) => SampleCountFlags.Count4Bit,
			var flags when flags.HasFlag(SampleCountFlags.Count2Bit) => SampleCountFlags.Count2Bit,
			_ => SampleCountFlags.Count1Bit
		};
	}
}

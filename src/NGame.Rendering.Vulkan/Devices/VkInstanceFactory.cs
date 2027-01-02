using System.Runtime.InteropServices;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Engine;
using NGame.Rendering.Vulkan.Engine.Helpers;
using Silk.NET.Core;
using Silk.NET.Core.Contexts;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.EXT;

namespace NGame.Rendering.Vulkan.Devices;



public class VkInstanceFactory(
	VulkanOptions vulkanOptions,
	Vk vk,
	IVkSurface vkSurface,
	VulkanLogger vulkanLogger,
	IVkInstanceDisposer vkInstanceDisposer
)
{
	public unsafe VkInstance Create()
	{
		if (vulkanOptions.ValidationIsEnabled)
		{
			AssertValidationLayerSupport(vk, vulkanOptions.ValidationLayers);
		}

		var appInfo = new ApplicationInfo
		{
			SType = StructureType.ApplicationInfo,
			PApplicationName = (byte*)Marshal.StringToHGlobalAnsi(vulkanOptions.ApplicationName),
			ApplicationVersion = new Version32(1, 0, 0),
			PEngineName = (byte*)Marshal.StringToHGlobalAnsi("NGame Engine"),
			EngineVersion = new Version32(0, 0, 1),
			ApiVersion = vulkanOptions.ApiVersion
		};


		var extensions = GetRequiredExtensions(vkSurface, vulkanOptions.ValidationIsEnabled);

		var debugCreateInfo =
			vulkanOptions.ValidationIsEnabled
				? vulkanLogger.CreateDebugMessengerCreateInfo()
				: default;

		var createInfo = new InstanceCreateInfo
		{
			SType = StructureType.InstanceCreateInfo,
			PApplicationInfo = &appInfo,
			EnabledExtensionCount = (uint)extensions.Length,
			PpEnabledExtensionNames = (byte**)SilkMarshal.StringArrayToPtr(extensions),
			PNext =
				vulkanOptions.ValidationIsEnabled
					? &debugCreateInfo
					: null,
			EnabledLayerCount =
				vulkanOptions.ValidationIsEnabled
					? (uint)vulkanOptions.ValidationLayers.Count
					: 0,
			PpEnabledLayerNames =
				vulkanOptions.ValidationIsEnabled
					? (byte**)SilkMarshal.StringArrayToPtr(
						vulkanOptions.ValidationLayers.ToArray()
					)
					: default
		};

		if (vk.CreateInstance(in createInfo, null, out var instance) != Result.Success)
		{
			throw new Exception("failed to create instance!");
		}

		Marshal.FreeHGlobal((nint)appInfo.PApplicationName);
		Marshal.FreeHGlobal((nint)appInfo.PEngineName);
		SilkMarshal.Free((nint)createInfo.PpEnabledExtensionNames);

		if (vulkanOptions.ValidationIsEnabled)
		{
			SilkMarshal.Free((nint)createInfo.PpEnabledLayerNames);
		}

		var vkInstance = new VkInstance(instance);
		vkInstanceDisposer.RegisterAppDisposalAction(_ =>
			vk.DestroyInstance(vkInstance, null));

		if (vulkanOptions.ValidationIsEnabled == false) return vkInstance;

		SetUpLogging(vk, vkInstance, debugCreateInfo, vkInstanceDisposer);

		return vkInstance;
	}


	private static unsafe void AssertValidationLayerSupport(
		Vk vk,
		IEnumerable<string> validationLayers
	)
	{
		uint layerCount = 0;
		vk.EnumerateInstanceLayerProperties(ref layerCount, null);
		var availableLayers = new LayerProperties[layerCount];
		fixed (LayerProperties* availableLayersPtr = availableLayers)
		{
			vk.EnumerateInstanceLayerProperties(ref layerCount, availableLayersPtr);
		}

		var availableLayerNames =
			availableLayers
				.Select(layer => Marshal.PtrToStringAnsi((IntPtr)layer.LayerName))
				.ToHashSet();

		var missingLayers =
			validationLayers
				.Except(availableLayerNames)
				.ToList();

		if (missingLayers.Count == 0) return;

		throw new InvalidOperationException(
			$"Validation layers unavailable: {string.Join(", ", missingLayers)}"
		);
	}


	private static unsafe string[] GetRequiredExtensions(
		IVkSurface vkSurface,
		bool enableValidationLayers
	)
	{
		var surfaceExtensions = vkSurface.GetRequiredExtensions(out var surfaceExtensionCount);
		var extensions = SilkMarshal.PtrToStringArray(
			(nint)surfaceExtensions,
			(int)surfaceExtensionCount
		);

		return
			enableValidationLayers == false
				? extensions
				: extensions
					.Append(ExtDebugUtils.ExtensionName)
					.ToArray();
	}


	private static unsafe void SetUpLogging(
		Vk vk,
		VkInstance vkInstance,
		DebugUtilsMessengerCreateInfoEXT debugCreateInfo,
		IVkInstanceDisposer vkInstanceDisposer
	)
	{
		if (!vk.TryGetInstanceExtension(vkInstance, out ExtDebugUtils debugUtils)) return;

		debugUtils.CreateDebugUtilsMessenger(
				vkInstance,
				in debugCreateInfo,
				null,
				out var debugMessenger
			)
			.EnsureSuccess();

		vkInstanceDisposer.RegisterAppDisposalAction(_ =>
			debugUtils.DestroyDebugUtilsMessenger(vkInstance, debugMessenger, null));
	}
}

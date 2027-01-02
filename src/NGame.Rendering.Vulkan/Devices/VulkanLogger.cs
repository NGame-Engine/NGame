using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices;



public class VulkanLogger(ILogger<VulkanLogger> logger)
{
	public unsafe DebugUtilsMessengerCreateInfoEXT CreateDebugMessengerCreateInfo() =>
		new()
		{
			SType = StructureType.DebugUtilsMessengerCreateInfoExt,
			MessageSeverity = DebugUtilsMessageSeverityFlagsEXT.VerboseBitExt |
							  DebugUtilsMessageSeverityFlagsEXT.WarningBitExt |
							  DebugUtilsMessageSeverityFlagsEXT.ErrorBitExt,
			MessageType = DebugUtilsMessageTypeFlagsEXT.GeneralBitExt |
						  DebugUtilsMessageTypeFlagsEXT.PerformanceBitExt |
						  DebugUtilsMessageTypeFlagsEXT.ValidationBitExt,
			PfnUserCallback = (DebugUtilsMessengerCallbackFunctionEXT)DebugCallback
		};


	private unsafe uint DebugCallback(
		DebugUtilsMessageSeverityFlagsEXT messageSeverity,
		DebugUtilsMessageTypeFlagsEXT messageTypes,
		DebugUtilsMessengerCallbackDataEXT* pCallbackData,
		void* pUserData
	)
	{
		var message = Marshal.PtrToStringAnsi((nint)pCallbackData->PMessage);

		var logLevel =
			messageSeverity switch
			{
				DebugUtilsMessageSeverityFlagsEXT.ErrorBitExt => LogLevel.Error,
				DebugUtilsMessageSeverityFlagsEXT.WarningBitExt => LogLevel.Warning,
				DebugUtilsMessageSeverityFlagsEXT.InfoBitExt => LogLevel.Information,
				DebugUtilsMessageSeverityFlagsEXT.VerboseBitExt => LogLevel.Debug,
				_ => LogLevel.Trace
			};

		if (logLevel < LogLevel.Error)
		{
			logger.Log(logLevel, "{Message}", message);
		}
		else
		{
			logger.Log(
				logLevel,
				"{Message}{NewLine}{StackTrace}",
				message,
				Environment.NewLine,
				new StackTrace().ToString()
			);
		}


		return Vk.False;
	}
}


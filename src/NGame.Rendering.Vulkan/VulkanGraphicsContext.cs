using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Devices;
using NGame.Rendering.Vulkan.Devices.MemoryInfos;
using NGame.Rendering.Vulkan.Engine;
using NGame.Rendering.Vulkan.Engine.Helpers;
using NGame.Rendering.Vulkan.Engine.Queues;
using NGame.Rendering.Vulkan.MemoryAllocations;
using NGame.Rendering.Vulkan.MemoryAllocations.Budgets;
using NGame.Rendering.Vulkan.MemoryAllocations.BufferAllocations;
using NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;
using NGame.Rendering.Vulkan.MemoryAllocations.ImageAllocations;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Core.Contexts;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace NGame.Rendering.Vulkan;



internal sealed class VulkanGraphicsContext : IDisposable
{
	private readonly VkInstanceDisposer _instanceDisposer;
	private readonly VulkanLogger _logger;
	private bool _disposed;


	public VulkanOptions Options { get; }
	public ILoggerFactory LoggerFactory { get; }
	public Vk Vk { get; }
	public VkInstance Instance { get; }
	public KhrSurface KhrSurface { get; }
	public VkSurfaceKhr Surface { get; }
	public VkPhysicalDevice PhysicalDevice { get; }
	public QueueFamilyConfiguration QueueFamilyConfiguration { get; }
	public QueueManager QueueManager { get; }
	public VkDevice Device { get; }
	public BufferAllocator BufferAllocator { get; }
	public ImageAllocator ImageAllocator { get; }
	public StagingBuffer StagingBuffer { get; }


	private VulkanGraphicsContext(
		VulkanOptions options,
		ILoggerFactory loggerFactory,
		Vk vk,
		VulkanLogger logger,
		VkInstanceDisposer instanceDisposer,
		VkInstance instance,
		KhrSurface khrSurface,
		VkSurfaceKhr surface,
		VkPhysicalDevice physicalDevice,
		QueueFamilyConfiguration queueFamilyConfiguration,
		VkDevice device,
		QueueManager queueManager,
		BufferAllocator bufferAllocator,
		ImageAllocator imageAllocator,
		StagingBuffer stagingBuffer
	)
	{
		Options = options;
		LoggerFactory = loggerFactory;
		Vk = vk;
		_logger = logger;
		_instanceDisposer = instanceDisposer;
		Instance = instance;
		KhrSurface = khrSurface;
		Surface = surface;
		PhysicalDevice = physicalDevice;
		QueueFamilyConfiguration = queueFamilyConfiguration;
		QueueManager = queueManager;
		Device = device;
		BufferAllocator = bufferAllocator;
		ImageAllocator = imageAllocator;
		StagingBuffer = stagingBuffer;
	}


	public static VulkanGraphicsContext Create(
		IVkSurface surface,
		VulkanOptions options,
		ILoggerFactory loggerFactory
	)
	{
		var vk = Vk.GetApi();
		var instanceDisposer = new VkInstanceDisposer(vk);
		var vulkanLogger = new VulkanLogger(loggerFactory.CreateLogger<VulkanLogger>());

		VkInstance instance;
		KhrSurface khrSurface;
		VkSurfaceKhr surfaceKhr;
		VkPhysicalDevice physicalDevice;
		QueueFamilyConfiguration queueFamilyConfiguration;
		VkDevice device;
		QueueManager queueManager;

		try
		{
			instance = new VkInstanceFactory(
					options,
					vk,
					surface,
					vulkanLogger,
					instanceDisposer
				)
				.Create();

			khrSurface = new KhrSurfaceFactory(vk, instance).Create();
			surfaceKhr = new VkSurfaceKhrFactory(
					khrSurface,
					surface,
					instance,
					instanceDisposer
				)
				.Create();

			var queueFamilyFinder = new QueueFamilyInformationFinder(
				vk,
				khrSurface,
				surfaceKhr
			);
			var deviceRater = new DefaultDeviceRater(
				loggerFactory.CreateLogger<DefaultDeviceRater>(),
				options,
				vk,
				khrSurface,
				surfaceKhr
			);
			physicalDevice = new PhysicalDevicePicker(
					vk,
					instance,
					queueFamilyFinder,
					deviceRater
				)
				.PickPhysicalDevice();

			queueFamilyConfiguration = new QueueFamilyConfigurationFactory(
					physicalDevice
				)
				.Create();

			device = new VkDeviceFactory(
					options,
					vk,
					physicalDevice,
					queueFamilyConfiguration
				)
				.Create();

			queueManager = new QueueManagerFactory(
					vk,
					device,
					queueFamilyConfiguration
				)
				.Create();
		}
		catch
		{
			instanceDisposer.Dispose();
			throw;
		}

		var memoryAllocatorOptions = new MemoryAllocatorOptions();
		var deviceMemoryInfo = new DeviceMemoryInfoFactory(
				Microsoft.Extensions.Options.Options.Create(memoryAllocatorOptions),
				vk,
				physicalDevice
			)
			.Create();
		var budgetProvider = new BudgetExtensionInfoProvider(
			vk,
			physicalDevice,
			options
		);
		var heapMemoryRepository = new HeapMemoryRepositoryFactory(
				loggerFactory.CreateLogger<MemorySpotAllocator>(),
				vk,
				device,
				physicalDevice,
				deviceMemoryInfo,
				budgetProvider
			)
			.Create();
		var memoryPreferenceFinder = new MemoryPreferenceFinderFactory(
			physicalDevice
		).Create();
		var memorySpotAllocator = new MemorySpotAllocator(
			loggerFactory.CreateLogger<MemorySpotAllocator>(),
			Microsoft.Extensions.Options.Options.Create(memoryAllocatorOptions),
			deviceMemoryInfo,
			memoryPreferenceFinder,
			heapMemoryRepository
		);

		var bufferAllocator = new BufferAllocator(
			loggerFactory.CreateLogger<BufferAllocator>(),
			vk,
			device,
			physicalDevice,
			new BufferExtensionAdapter(vk, device),
			new BufferDeviceAddressExt(
				loggerFactory.CreateLogger<BufferDeviceAddressExt>(),
				options
			),
			memorySpotAllocator
		);
		var imageAllocator = new ImageAllocator(
			loggerFactory.CreateLogger<ImageAllocator>(),
			vk,
			device,
			new ImageExtensionAdapter(vk, device),
			memorySpotAllocator
		);
		var stagingBuffer = new StagingBuffer(vk, device, bufferAllocator, queueManager);

		return new VulkanGraphicsContext(
			options,
			loggerFactory,
			vk,
			vulkanLogger,
			instanceDisposer,
			instance,
			khrSurface,
			surfaceKhr,
			physicalDevice,
			queueFamilyConfiguration,
			device,
			queueManager,
			bufferAllocator,
			imageAllocator,
			stagingBuffer
		);
	}


	public void WaitIdle() => Vk.DeviceWaitIdle(Device).EnsureSuccess();


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		if (Device.Device.Handle != 0)
		{
			WaitIdle();
		}

		StagingBuffer.Dispose();
		((IDisposable)QueueManager).Dispose();
		((IDisposable)Device).Dispose();
		_instanceDisposer.Dispose();
	}
}


using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Devices;



public class VkDevice : IDisposable
{
	private readonly Vk _vk;


	public VkDevice(
		Vk vk,
		Device device,
		PhysicalDeviceFeatures enabledFeatures,
		SampleCountFlags maxUsableSampleCount
	)
	{
		_vk = vk;
		EnabledFeatures = enabledFeatures;
		MaxUsableSampleCount = maxUsableSampleCount;
		Device = device;
	}


	public event Action? BeforeDisposed;

	public Device Device { get; }
	public PhysicalDeviceFeatures EnabledFeatures { get; }
	public SampleCountFlags MaxUsableSampleCount { get; }

	public static implicit operator Device(VkDevice device) => device.Device;


	unsafe void IDisposable.Dispose()
	{
		BeforeDisposed?.Invoke();
		_vk.DestroyDevice(Device, null);
	}
}


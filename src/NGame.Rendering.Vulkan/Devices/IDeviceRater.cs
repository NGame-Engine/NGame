namespace NGame.Rendering.Vulkan.Devices;



public interface IDeviceRater
{
	int? RatePhysicalDevice(VkPhysicalDevice vkPhysicalDevice);
}


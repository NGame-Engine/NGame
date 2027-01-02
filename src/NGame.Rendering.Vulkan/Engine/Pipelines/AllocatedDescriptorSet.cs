using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Pipelines;



public class AllocatedDescriptorSet(
	DescriptorPool descriptorPool,
	DescriptorSet descriptorSet
)
{
	// ReSharper disable MemberCanBePrivate.Global
	public DescriptorPool DescriptorPool { get; } = descriptorPool;
	public DescriptorSet DescriptorSet { get; } = descriptorSet;
	// ReSharper restore MemberCanBePrivate.Global


	public static implicit operator DescriptorSet(AllocatedDescriptorSet descriptorSet) =>
		descriptorSet.DescriptorSet;


	public unsafe void Destroy(Vk vk, Device device)
	{
		vk.DestroyDescriptorPool(device, DescriptorPool, null);
	}
}


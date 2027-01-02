namespace NGame.Rendering.Vulkan.Engine.Queues;



public class QueueFamilyConfiguration(
	uint graphicsFamilyIndex,
	uint? dedicatedPresentFamilyIndex,
	uint? dedicatedTransferFamilyIndex
)
{
	public uint GraphicsFamilyIndex { get; } = graphicsFamilyIndex;
	public uint? DedicatedPresentFamilyIndex { get; } = dedicatedPresentFamilyIndex;
	public uint? DedicatedTransferFamilyIndex { get; } = dedicatedTransferFamilyIndex;


	public ISet<uint> GetAllFamilyIndices() =>
		new[]
			{
				GraphicsFamilyIndex,
				DedicatedPresentFamilyIndex,
				DedicatedTransferFamilyIndex
			}
			.Where(x => x != null)
			.Select(x => x!.Value)
			.ToHashSet();


	public uint[] GetFamiliesNeedingSwapchainAccess() =>
		DedicatedPresentFamilyIndex != null
			? [GraphicsFamilyIndex, DedicatedPresentFamilyIndex.Value]
			: [GraphicsFamilyIndex];
}


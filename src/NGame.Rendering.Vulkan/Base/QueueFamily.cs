using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Base;



public class QueueFamily(
	uint index,
	QueueFlags queueFlags,
	bool presentingIsSupported
)
{
	public uint Index { get; } = index;
	public QueueFlags QueueFlags { get; } = queueFlags;
	public bool PresentingIsSupported { get; } = presentingIsSupported;

	public bool HasGraphicsFlag => QueueFlags.HasFlag(QueueFlags.GraphicsBit);
}


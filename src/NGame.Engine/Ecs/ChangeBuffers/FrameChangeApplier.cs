using NGame.Ecs.Components;
using NGame.UpdateLoop;

namespace NGame.Ecs.ChangeBuffers;



internal class FrameChangeApplier(
	ChangeBuffer changeBuffer,
	IComponentEventHub componentEventHub
) : IUpdateable
{
	public void Update()
	{
		changeBuffer.ApplyChanges();

		// Events are called in a second step, after components have been
		// added and removed, so that event listeners can not change the
		// list of additions and removals while it is being iterated.
		componentEventHub.FlushEvents();
	}
}

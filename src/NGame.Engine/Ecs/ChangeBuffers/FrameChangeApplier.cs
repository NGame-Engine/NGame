using NGame.Engine;
using NGame.UpdateLoop;

namespace NGame.Ecs.ChangeBuffers;



internal class FrameChangeApplier(IEcs ecs) : IUpdateable
{
	public void Update()
	{
		ecs.ApplyChanges();
	}
}

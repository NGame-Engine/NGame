using NGame.UpdateLoop;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public class UpdateLoopOptions
{
	public TimeSpan? FixedTimeStep { get; set; }
	public bool ForceOneUpdatePerDraw { get; set; }

	public ThreadThrottler ThreadThrottler { get; set; } = new();
}

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public class UpdateLoopOptions
{
	public TimeSpan? FixedTimeStep { get; init; }
	public bool ForceOneUpdatePerDraw { get; init; }
	public int MaxUpdatesPerCall { get; init; } = 5;
}

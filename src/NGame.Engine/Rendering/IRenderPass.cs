namespace NGame.Rendering;



/// <summary>
/// Contributes renderables to every frame. Register implementations in the
/// service container; the platform calls them during its draw phase.
/// </summary>
public interface IRenderPass
{
	/// <summary>Adds this pass's renderables to the current frame.</summary>
	void Collect(IRenderFrame frame);
}

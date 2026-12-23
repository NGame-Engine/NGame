using System.Numerics;

namespace NGame.Rendering;



/// <summary>
/// Collects renderables for one frame. Passed by the platform to every
/// registered <see cref="IRenderPass"/>.
/// </summary>
public interface IRenderFrame
{
	/// <summary>The render surface size in pixels.</summary>
	Vector2 ViewportSize { get; }


	/// <summary>
	/// Adds a batch of triangles to the frame's shared render list.
	/// </summary>
	void Draw(in TriangleDraw draw);
}

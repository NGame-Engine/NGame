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


	/// <summary>The current camera's view matrix.</summary>
	Matrix4x4 CameraView { get; }


	/// <summary>The current camera's combined view and projection matrix.</summary>
	Matrix4x4 CameraViewProjection { get; }


	/// <summary>
	/// Returns the camera-space depth of a world position for render ordering.
	/// </summary>
	float GetDepth(Vector3 worldPosition) =>
			Vector3.Transform(worldPosition, CameraView).Z;


	/// <summary>
	/// Adds a batch of triangles to the frame's shared render list.
	/// </summary>
	void Draw(in TriangleDraw draw);


	/// <summary>
	/// Adds a sprite to the frame's shared render list.
	/// </summary>
	void Draw(in SpriteDraw draw);


	/// <summary>
	/// Adds a tilemap to the frame's shared render list.
	/// </summary>
	void Draw(in TileMapDraw draw);
}

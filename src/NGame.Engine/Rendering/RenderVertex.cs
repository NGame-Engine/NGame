using System.Numerics;

namespace NGame.Rendering;



/// <summary>
/// A vertex of the platform-agnostic 2D draw service.
/// </summary>
public readonly record struct RenderVertex(
		Vector3 Position,
		Vector4 Color,
		Vector2 TextureCoordinate
);

using System.Numerics;
using System.Runtime.InteropServices;

namespace NGame.Rendering;



/// <summary>
/// A vertex of the platform-agnostic 2D draw service.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly struct RenderVertex(
		Vector3 position,
		Vector4 color,
		Vector2 textureCoordinate
)
{
	public readonly Vector3 Position = position;
	public readonly Vector4 Color = color;
	public readonly Vector2 TextureCoordinate = textureCoordinate;
}

using System.Numerics;
using System.Runtime.InteropServices;

namespace NGame.Platform.Desktop.Graphics.Sprites;



[StructLayout(LayoutKind.Sequential)]
internal struct GpuSprite
{
	public Vector4 Color;
	public Matrix4x4 Transform;
	public Vector2 Pivot;
	public int RectangleId;
	public float BytePadding;
}

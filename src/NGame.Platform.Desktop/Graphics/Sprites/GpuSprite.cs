using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Sprites;



[StructLayout(LayoutKind.Sequential)]
internal struct GpuSprite
{
	public Matrix4x4 Transform;
	public Vector2 Pivot;
	public Color32 Color;
	public int RectangleId;
}

using System.Numerics;
using System.Runtime.InteropServices;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



[StructLayout(LayoutKind.Sequential)]
internal struct GpuTileMap
{
	public Matrix4x4 Transform;
	public Vector2 UvSize;
	public Vector2 HalfTexel;
}

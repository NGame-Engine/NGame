using System.Numerics;
using System.Runtime.InteropServices;

namespace NGame.Platform.Desktop.Graphics.TileMaps;


[StructLayout(LayoutKind.Sequential)]
public struct GpuTile
{
	public Vector2 Position;
	public Vector2 UV;
}

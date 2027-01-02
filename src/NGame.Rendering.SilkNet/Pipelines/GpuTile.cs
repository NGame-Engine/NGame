using System.Numerics;
using System.Runtime.InteropServices;

namespace NGame.Rendering.SilkNet.Pipelines;



[StructLayout(LayoutKind.Sequential)]
internal struct GpuTile
{
	public Vector2 Position;
	public Vector2 UV;
}

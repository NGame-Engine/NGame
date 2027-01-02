using System.Numerics;
using System.Runtime.InteropServices;

namespace NGame.Rendering.SilkNet.Pipelines;



[StructLayout(LayoutKind.Sequential)]
internal struct GpuSprite
{
	public Matrix4x4 Transform;
	public Vector4 TextureRect;
	public Vector4 Color;
	public Vector2 Pivot;
}

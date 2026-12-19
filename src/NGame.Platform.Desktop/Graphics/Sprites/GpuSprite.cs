using System.Numerics;
using System.Runtime.InteropServices;

namespace NGame.Platform.Desktop.Graphics.Sprites;



[StructLayout(LayoutKind.Sequential)]
public struct GpuSprite
{
	public Vector4 Color;
	public Vector4 MatrixPart1;
	public Vector2 Position;
	public Vector2 Offset;
	public int RectangleId;
	public Vector3 BytePadding;


	public Matrix4x4 Transform
	{
		set
		{
			MatrixPart1.X = value.M11;
			MatrixPart1.Y = value.M12;
			MatrixPart1.Z = value.M21;
			MatrixPart1.W = value.M22;
			Position.X = value.M41;
			Position.Y = value.M42;
		}
	}
}

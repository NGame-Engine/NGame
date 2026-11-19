using System.Numerics;

namespace NGame.Platform.Desktop.Graphics.Apis;



public struct GpuSprite
{
	public Matrix4x4 Transform;

	public Vector4 Color;
	public Vector4 SpriteRectangle;
	public Vector4 TextureIdAndOffset;

	public uint TextureId
	{
		readonly get => (uint)TextureIdAndOffset.Z;
		set => TextureIdAndOffset.Z = value;
	}


	public Vector2 Offset
	{
		set
		{
			TextureIdAndOffset.X = value.X;
			TextureIdAndOffset.Y = value.Y;
		}
	}
}

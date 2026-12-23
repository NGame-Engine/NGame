using System.Numerics;
using System.Runtime.InteropServices;
using FontStashSharp.Interfaces;

namespace NGame.Platform.Desktop.Graphics.Common;



[StructLayout(LayoutKind.Sequential)]
internal struct QuadVertex
{
	public Vector3 Position;
	public Vector4 Color;
	public Vector2 TexCoord;


	public static QuadVertex FromFontStashSharp(in VertexPositionColorTexture src) =>
		new()
		{
			Position = src.Position,
			Color =
				new Vector4(
					src.Color.R / 255f,
					src.Color.G / 255f,
					src.Color.B / 255f,
					src.Color.A / 255f
				),
			TexCoord = src.TextureCoordinate,
		};
}

using System.Drawing;
using System.Numerics;

namespace NGame.Engine;



public static class SystemDrawingExtensions
{
	extension(Color color)
	{
		public Vector4 ToVector4() => new(color.R, color.G, color.B, color.A);
	}



	extension(Size size)
	{
		public Vector2 ToVector2() => new(size.Width, size.Height);
	}



	extension(Rectangle rectangle)
	{
		public RectangleF Normalize(Size totalSize) =>
			new()
			{
				X = (float)rectangle.X / totalSize.Width,
				Y = (float)rectangle.Y / totalSize.Height,
				Width = (float)rectangle.Width / totalSize.Width,
				Height = (float)rectangle.Height / totalSize.Height
			};
	}
}

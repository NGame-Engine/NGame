using System.Drawing;
using System.Numerics;

namespace NGame.Platform.Desktop.Graphics;



public static class SystemDrawingExtensions
{
	public static Vector4 ToVector4(this Color color) =>
		new Vector4(color.R, color.G, color.B, color.A) / 255f;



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

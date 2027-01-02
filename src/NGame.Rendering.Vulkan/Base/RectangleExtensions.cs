using System.Drawing;
using System.Numerics;

namespace NGame.Rendering.Vulkan.Base;



public static class RectangleExtensions
{
	public static Vector4 ToRelativeVector4(this Rectangle rectangle, Size size) =>
		new()
		{
			X = (float)rectangle.X / size.Width,
			Y = (float)rectangle.Y / size.Height,
			Z = (float)rectangle.Width / size.Width,
			W = (float)rectangle.Height / size.Height
		};
}


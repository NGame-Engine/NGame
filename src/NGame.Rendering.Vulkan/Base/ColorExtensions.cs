using System.Drawing;
using System.Numerics;

namespace NGame.Rendering.Vulkan.Base;



public static class ColorExtensions
{
	public static Vector4 ToVector4(this Color color) =>
		new Vector4(color.R, color.G, color.B, color.A) / 255f;
}


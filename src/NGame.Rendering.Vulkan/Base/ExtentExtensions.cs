using System.Drawing;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Base;



public static class ExtentExtensions
{
	public static Extent3D ToExtent3D(this Extent2D input, uint depth = 1U) =>
		new()
		{
			Width = input.Width,
			Height = input.Height,
			Depth = depth
		};


	public static Extent2D Clamp(this Extent2D extent2D, Extent2D min, Extent2D max) =>
		new()
		{
			Width = Math.Clamp(extent2D.Width, min.Width, max.Width),
			Height = Math.Clamp(extent2D.Height, min.Height, max.Height)
		};


	public static Size ToSize(this Extent2D extent2D) =>
		new((int)extent2D.Width, (int)extent2D.Height);


	public static Size ToSize(this Extent3D extent3D) =>
		extent3D.Depth != 1u
			? throw new InvalidOperationException()
			: new Size((int)extent3D.Width, (int)extent3D.Height);


	public static Extent3D ToExtent3D(this Size size, uint depth = 1U) =>
		new()
		{
			Width = (uint)size.Width,
			Height = (uint)size.Height,
			Depth = depth
		};
}

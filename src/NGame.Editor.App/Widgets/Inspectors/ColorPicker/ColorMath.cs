using NGame.Editor;

namespace NGame.Editor.App.Widgets.Inspectors.ColorPicker;



internal readonly record struct HsvColor(double H, double S, double V);

internal readonly record struct HslColor(double H, double S, double L);



internal static class ColorMath
{
	public static HsvColor RgbToHsv(EditorColor color)
	{
		var r = color.R / 255.0;
		var g = color.G / 255.0;
		var b = color.B / 255.0;

		var max = Math.Max(r, Math.Max(g, b));
		var min = Math.Min(r, Math.Min(g, b));
		var delta = max - min;

		var hue = delta <= double.Epsilon ? 0 : Hue(r, g, b, max, delta);
		var saturation = max <= 0 ? 0 : delta / max;

		return new HsvColor(hue, saturation, max);
	}


	public static EditorColor HsvToRgb(
		double hue,
		double saturation,
		double value,
		byte alpha
	)
	{
		var h = NormalizeHue(hue);
		var s = Math.Clamp(saturation, 0, 1);
		var v = Math.Clamp(value, 0, 1);

		var chroma = v * s;
		var x = chroma * (1 - Math.Abs(((h / 60) % 2) - 1));
		var m = v - chroma;

		var (r, g, b) = ChromaComponents(h, chroma, x);
		return ToColor(r + m, g + m, b + m, alpha);
	}


	public static HslColor RgbToHsl(EditorColor color)
	{
		var r = color.R / 255.0;
		var g = color.G / 255.0;
		var b = color.B / 255.0;

		var max = Math.Max(r, Math.Max(g, b));
		var min = Math.Min(r, Math.Min(g, b));
		var delta = max - min;
		var lightness = (max + min) / 2;

		var hue = delta <= double.Epsilon ? 0 : Hue(r, g, b, max, delta);
		var denominator = 1 - Math.Abs((2 * lightness) - 1);
		var saturation = delta <= double.Epsilon || denominator <= 0
			? 0
			: delta / denominator;

		return new HslColor(hue, saturation, lightness);
	}


	public static EditorColor HslToRgb(
		double hue,
		double saturation,
		double lightness,
		byte alpha
	)
	{
		var h = NormalizeHue(hue);
		var s = Math.Clamp(saturation, 0, 1);
		var l = Math.Clamp(lightness, 0, 1);

		var chroma = (1 - Math.Abs((2 * l) - 1)) * s;
		var x = chroma * (1 - Math.Abs(((h / 60) % 2) - 1));
		var m = l - (chroma / 2);

		var (r, g, b) = ChromaComponents(h, chroma, x);
		return ToColor(r + m, g + m, b + m, alpha);
	}


	public static double NormalizeHue(double hue)
	{
		var normalized = hue % 360;
		return normalized < 0 ? normalized + 360 : normalized;
	}


	private static double Hue(
		double r,
		double g,
		double b,
		double max,
		double delta
	)
	{
		double hue;

		if (max == r)
		{
			hue = 60 * (((g - b) / delta) % 6);
		}
		else if (max == g)
		{
			hue = 60 * (((b - r) / delta) + 2);
		}
		else
		{
			hue = 60 * (((r - g) / delta) + 4);
		}

		return NormalizeHue(hue);
	}


	private static (double R, double G, double B) ChromaComponents(
		double hue,
		double chroma,
		double x
	)
	{
		return (int)(hue / 60) switch
		{
			0 => (chroma, x, 0),
			1 => (x, chroma, 0),
			2 => (0, chroma, x),
			3 => (0, x, chroma),
			4 => (x, 0, chroma),
			_ => (chroma, 0, x),
		};
	}


	private static EditorColor ToColor(
		double r,
		double g,
		double b,
		byte alpha
	) =>
		new(
			ToByte(r),
			ToByte(g),
			ToByte(b),
			alpha
		);


	private static byte ToByte(double value) =>
		(byte)Math.Clamp(
			(int)Math.Round(
				Math.Clamp(value, 0, 1) * 255,
				MidpointRounding.AwayFromZero
			),
			0,
			255
		);
}

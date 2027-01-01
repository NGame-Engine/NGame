using AwesomeAssertions;
using NGame.Editor;
using NGame.Editor.App.Widgets.Inspectors.ColorPicker;

namespace NGame.Editor.App.Tests.Widgets;



public class ColorMathTests
{
	[Theory]
	[InlineData(220, 20, 60, 255)]
	[InlineData(0, 0, 0, 255)]
	[InlineData(255, 255, 255, 255)]
	[InlineData(128, 128, 128, 128)]
	[InlineData(0, 255, 0, 100)]
	[InlineData(12, 200, 175, 42)]
	public void Hsv_RoundTripsRgb(byte r, byte g, byte b, byte a)
	{
		var color = new EditorColor(r, g, b, a);

		var hsv = ColorMath.RgbToHsv(color);

		ColorMath.HsvToRgb(hsv.H, hsv.S, hsv.V, a).Should().Be(color);
	}


	[Theory]
	[InlineData(220, 20, 60, 255)]
	[InlineData(0, 0, 0, 255)]
	[InlineData(255, 255, 255, 255)]
	[InlineData(128, 128, 128, 128)]
	[InlineData(0, 255, 0, 100)]
	[InlineData(12, 200, 175, 42)]
	public void Hsl_RoundTripsRgb(byte r, byte g, byte b, byte a)
	{
		var color = new EditorColor(r, g, b, a);

		var hsl = ColorMath.RgbToHsl(color);

		ColorMath.HslToRgb(hsl.H, hsl.S, hsl.L, a).Should().Be(color);
	}


	[Fact]
	public void Hsv_MatchesKnownColor()
	{
		var hsv = ColorMath.RgbToHsv(new EditorColor(255, 0, 0, 255));

		hsv.H.Should().BeApproximately(0, 0.0001);
		hsv.S.Should().BeApproximately(1, 0.0001);
		hsv.V.Should().BeApproximately(1, 0.0001);
	}


	[Fact]
	public void Hsl_MatchesKnownColor()
	{
		var hsl = ColorMath.RgbToHsl(new EditorColor(255, 0, 0, 255));

		hsl.H.Should().BeApproximately(0, 0.0001);
		hsl.S.Should().BeApproximately(1, 0.0001);
		hsl.L.Should().BeApproximately(0.5, 0.0001);
	}
}

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Engine.Tests.Engine.Numerics;



public class Color32Tests
{
	[Fact]
	public void Layout_IsFourBytesInRgbaOrder()
	{
		Unsafe.SizeOf<Color32>().Should().Be(4);
		Marshal.OffsetOf<Color32>(nameof(Color32.R)).Should().Be(0);
		Marshal.OffsetOf<Color32>(nameof(Color32.G)).Should().Be(1);
		Marshal.OffsetOf<Color32>(nameof(Color32.B)).Should().Be(2);
		Marshal.OffsetOf<Color32>(nameof(Color32.A)).Should().Be(3);
	}


	[Theory]
	[InlineData("#DC143CFF", 220, 20, 60, 255)]
	[InlineData("DC143CFF", 220, 20, 60, 255)]
	[InlineData("#DC143C", 220, 20, 60, 255)]
	[InlineData("#00000000", 0, 0, 0, 0)]
	public void TryParse_ReadsHex(
		string text,
		byte r,
		byte g,
		byte b,
		byte a
	)
	{
		Color32.TryParse(text, out var color).Should().BeTrue();
		color.Should().Be(new Color32(r, g, b, a));
	}


	[Theory]
	[InlineData("")]
	[InlineData("#12345")]
	[InlineData("#GG0000")]
	[InlineData("red")]
	public void TryParse_RejectsInvalidText(string text)
	{
		Color32.TryParse(text, out _).Should().BeFalse();
	}


	[Fact]
	public void ToHexString_UsesEightDigits()
	{
		new Color32(220, 20, 60, 10).ToHexString().Should().Be("#DC143C0A");
	}
}

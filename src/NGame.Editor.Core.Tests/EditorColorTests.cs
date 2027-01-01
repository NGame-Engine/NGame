using AwesomeAssertions;
using NGame.Editor;

namespace NGame.Editor.Core.Tests;



public class EditorColorTests
{
	[Theory]
	[InlineData("#DC143CFF", 220, 20, 60, 255)]
	[InlineData("#112233", 0x11, 0x22, 0x33, 255)]
	[InlineData("00000000", 0, 0, 0, 0)]
	public void TryParse_ReadsHex(
		string text,
		byte r,
		byte g,
		byte b,
		byte a
	)
	{
		EditorColor.TryParse(text, out var color).Should().BeTrue();
		color.Should().Be(new EditorColor(r, g, b, a));
	}


	[Theory]
	[InlineData("")]
	[InlineData("#12345")]
	[InlineData("#GG0000")]
	public void TryParse_RejectsInvalidText(string text)
	{
		EditorColor.TryParse(text, out _).Should().BeFalse();
	}


	[Fact]
	public void ToHexString_UsesEightDigits()
	{
		new EditorColor(220, 20, 60, 10).ToHexString().Should().Be("#DC143C0A");
	}
}

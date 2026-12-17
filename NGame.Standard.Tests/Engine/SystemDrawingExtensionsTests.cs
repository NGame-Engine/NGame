using System.Drawing;
using System.Numerics;
using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Standard.Tests.Engine;



public class SystemDrawingExtensionsTests
{
	[Fact]
	public void ColorToVector4_MapsRgbaChannels()
	{
		Color.FromArgb(255, 10, 20, 30)
			.ToVector4()
			.Should()
			.Be(new Vector4(10, 20, 30, 255));
	}


	[Fact]
	public void SizeToVector2_MapsWidthAndHeight()
	{
		new Size(1024, 768).ToVector2().Should().Be(new Vector2(1024, 768));
	}


	[Fact]
	public void Normalize_DividesRectangleByTotalSize()
	{
		var rectangle = new Rectangle(10, 20, 40, 80);

		var normalized = rectangle.Normalize(new Size(100, 200));

		normalized.X.Should().Be(0.1f);
		normalized.Y.Should().Be(0.1f);
		normalized.Width.Should().Be(0.4f);
		normalized.Height.Should().Be(0.4f);
	}
}

using AwesomeAssertions;

namespace NGame.Rendering.SilkNet.Apis;



public class TexturePixelConverterTests
{
	[Fact]
	public void ToRgba_ExpandsAlpha8ToWhiteWithAlpha()
	{
		var act = TexturePixelConverter.ToRgba([1, 2], TextureFormat.Alpha8, 2);

		act.Should().Equal(
			byte.MaxValue,
			byte.MaxValue,
			byte.MaxValue,
			1,
			byte.MaxValue,
			byte.MaxValue,
			byte.MaxValue,
			2
		);
	}


	[Fact]
	public void ToRgba_RejectsWrongPixelCount()
	{
		var act = () => TexturePixelConverter.ToRgba([1, 2], TextureFormat.Rgba8, 2);

		act.Should().Throw<ArgumentException>();
	}


	[Fact]
	public void ToRgba_AllowsTrailingBytesForRgba8()
	{
		var act = TexturePixelConverter.ToRgba([1, 2, 3, 4, 5], TextureFormat.Rgba8, 1);

		act.Should().Equal(1, 2, 3, 4, 5);
	}
}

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
}

using AwesomeAssertions;

namespace NGame.Rendering.SilkNet;



public class GlVersionParserTests
{
	[Theory]
	[InlineData("OpenGL ES 3.0")]
	[InlineData("OpenGL ES 3.2 (ANGLE)")]
	[InlineData("OpenGL ES 3.1 Mesa")]
	public void Parse_RecognizesOpenGlEs3(string version)
	{
		GlVersionParser.Parse(version).Should().Be(GlDialect.OpenGlEs3);
	}


	[Theory]
	[InlineData("3.3.0 NVIDIA")]
	[InlineData("4.6 (Core Profile) Mesa")]
	[InlineData("4.1 INTEL")]
	public void Parse_RecognizesDesktopOpenGl33(string version)
	{
		GlVersionParser.Parse(version).Should().Be(GlDialect.DesktopOpenGl3);
	}


	[Theory]
	[InlineData("OpenGL ES 2.0")]
	[InlineData("3.2.0")]
	[InlineData("")]
	public void Parse_RejectsUnsupportedOrMissingVersion(string version)
	{
		var act = () => GlVersionParser.Parse(version);

		act.Should().Throw<NotSupportedException>();
	}
}

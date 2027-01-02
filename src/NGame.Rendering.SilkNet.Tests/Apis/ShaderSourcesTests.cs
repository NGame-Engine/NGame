using AwesomeAssertions;
using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Apis;



public class ShaderSourcesTests
{
	[Fact]
	public void BuildSource_UsesEsHeaderWithFragmentPrecision()
	{
		var source = ShaderSources.BuildSource(
			GlDialect.OpenGlEs3,
			ShaderType.FragmentShader,
			"void main() {}"
		);

		source.Should().StartWith(
			"#version 300 es\nprecision mediump float;\n#define NGAME_HIGHP highp\n"
		);
	}


	[Fact]
	public void BuildSource_UsesDesktopHeader()
	{
		var source = ShaderSources.BuildSource(
			GlDialect.DesktopOpenGl3,
			ShaderType.VertexShader,
			"void main() {}"
		);

		source.Should().StartWith("#version 330 core\n#define NGAME_HIGHP\n");
	}


	[Theory]
	[InlineData("sprite.vert", ShaderType.VertexShader)]
	[InlineData("sprite.frag", ShaderType.FragmentShader)]
	[InlineData("tilemap.vert", ShaderType.VertexShader)]
	[InlineData("tilemap.frag", ShaderType.FragmentShader)]
	[InlineData("triangle.vert", ShaderType.VertexShader)]
	[InlineData("triangle.frag", ShaderType.FragmentShader)]
	public void Load_ReadsEmbeddedShader(string fileName, ShaderType shaderType)
	{
		var source = ShaderSources.Load(
			GlDialect.OpenGlEs3,
			fileName,
			shaderType
		);

		source.Should().StartWith("#version 300 es\n");
	}
}

using System.Reflection;
using System.Text;
using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Apis;



internal static class ShaderSources
{
	private static readonly Assembly ShaderAssembly = typeof(ShaderSources).Assembly;


	public static string Load(GlDialect dialect, string fileName, ShaderType shaderType)
	{
		var resourceName = $"NGame.Rendering.SilkNet.Shaders.{fileName}";
		using var stream = ShaderAssembly.GetManifestResourceStream(resourceName)
			?? throw new InvalidOperationException(
				$"Shader resource '{resourceName}' was not found."
			);
		using var reader = new StreamReader(stream, Encoding.UTF8);
		var body = reader.ReadToEnd();
		return BuildSource(dialect, shaderType, body);
	}


	internal static string BuildSource(
		GlDialect dialect,
		ShaderType shaderType,
		string body
	)
	{
		var header = dialect switch
		{
			GlDialect.OpenGlEs3 when shaderType == ShaderType.FragmentShader =>
				"#version 300 es\nprecision mediump float;\n#define NGAME_HIGHP highp\n",
			GlDialect.OpenGlEs3 =>
				"#version 300 es\n#define NGAME_HIGHP highp\n",
			GlDialect.DesktopOpenGl3 =>
				"#version 330 core\n#define NGAME_HIGHP\n",
			_ => throw new ArgumentOutOfRangeException(nameof(dialect)),
		};

		return header + body;
	}
}

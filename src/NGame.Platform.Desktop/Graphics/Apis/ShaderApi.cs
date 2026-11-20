using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class ShaderApi(LowLevelCalls lowLevelCalls)
{
	public uint CompileShader(string vertexSource, string fragmentSource)
	{
		var vertexShaderId = CompileSource(ShaderType.VertexShader, vertexSource);
		var fragmentShaderId = CompileSource(ShaderType.FragmentShader, fragmentSource);
		return lowLevelCalls.CompileShader(vertexShaderId, fragmentShaderId);
	}


	private uint CompileSource(ShaderType shaderType, string source)
	{
		var shaderId = lowLevelCalls.CompileShaderSource(shaderType, source);
		var error = lowLevelCalls.GetShaderError(shaderId);
		if (error == "") return shaderId;
		throw new Exception($"Unable to compile {shaderType} shader: {error}");
	}


	public int GetUniformLocation(uint programId, string name)
	{
		var location = lowLevelCalls.GetUniformLocation(programId, name);

		return location == -1
			? throw new Exception($"Uniform '{name}' not found on shader.")
			: location;
	}
}

using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class ShaderApi(LowLevelCalls lowLevelCalls)
{
	public uint CompileShader(string vertexSource, string fragmentSource)
	{
		var vertexShaderId = CompileSource(ShaderType.VertexShader, vertexSource);
		
		uint fragmentShaderId;
		try
		{
			fragmentShaderId = CompileSource(ShaderType.FragmentShader, fragmentSource);
		}
		catch
		{
			lowLevelCalls.DeleteShader(vertexShaderId);
			throw;
		}
		
		var programId = lowLevelCalls.CompileShader(vertexShaderId, fragmentShaderId);
		var error = lowLevelCalls.GetProgramError(programId);
		if (error == "") return programId;

		lowLevelCalls.DeleteProgram(programId);
		throw new Exception($"Unable to link shader program: {error}");
	}


	private uint CompileSource(ShaderType shaderType, string source)
	{
		var shaderId = lowLevelCalls.CompileShaderSource(shaderType, source);
		var error = lowLevelCalls.GetShaderError(shaderId);
		if (error == "") return shaderId;

		lowLevelCalls.DeleteShader(shaderId);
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

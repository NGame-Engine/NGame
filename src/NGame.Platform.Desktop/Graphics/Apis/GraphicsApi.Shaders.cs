using System.Numerics;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public partial class GraphicsApi
{
	public uint CompileShader(string vertexSource, string fragmentSource)
	{
		uint vertexShaderId = CompileSource(ShaderType.VertexShader, vertexSource);
		uint fragmentShaderId = CompileSource(ShaderType.FragmentShader, fragmentSource);

		uint programId = gl.CreateProgram();
		gl.AttachShader(programId, vertexShaderId);
		gl.AttachShader(programId, fragmentShaderId);
		gl.LinkProgram(programId);

		gl.DetachShader(programId, vertexShaderId);
		gl.DetachShader(programId, fragmentShaderId);
		gl.DeleteShader(vertexShaderId);
		gl.DeleteShader(fragmentShaderId);

		return programId;
	}


	private uint CompileSource(ShaderType shaderType, string source)
	{
		uint shaderId = gl.CreateShader(shaderType);
		gl.ShaderSource(shaderId, source);
		gl.CompileShader(shaderId);

		gl.GetShader(shaderId, ShaderParameterName.CompileStatus, out int success);
		if (success != 0) return shaderId;

		var shaderInfoLog = gl.GetShaderInfoLog(shaderId);
		throw new Exception($"Unable to compile {shaderType} shader: {shaderInfoLog}");
	}


	public int GetUniformLocation(uint programId, string name)
	{
		var location = gl.GetUniformLocation(programId, name);

		return location == -1
			? throw new Exception("startIndex uniform not found on shader.")
			: location;
	}


	public void UseProgram(uint shaderId) => gl.UseProgram(shaderId);

	public void Uniform(int id, int value) => gl.Uniform1(id, value);


	public unsafe void UniformMatrix4(int location, Matrix4x4 matrix) =>
		gl.UniformMatrix4(
			location,
			1,
			false,
			(float*)&matrix
		);


	public void DeleteProgram(uint id) => gl.DeleteProgram(id);
}

using System.Text;
using NGame.Assets;
using NGame.Engine;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Common;



public class QuadShader(uint programId, int projectionLocation)
{
	public uint ProgramId { get; } = programId;
	public int ProjectionLocation { get; } = projectionLocation;
}



public class QuadShaderFactory(
	GL gl,
	IAssetProvider assetProvider
) : IFactory<QuadShader>
{
	public QuadShader Create()
	{
		var vertexAssetId = Guid.Parse("b16c5edc-1afe-4a4e-9cfd-ebc58c4da8f9");
		uint vertexShaderId = CompileSource(ShaderType.VertexShader, vertexAssetId);

		var fragmentAssetId = Guid.Parse("8fd0501b-824c-4bac-b185-b5ae56c8e698");
		uint fragmentShaderId = CompileSource(ShaderType.FragmentShader, fragmentAssetId);

		uint programId = gl.CreateProgram();
		gl.AttachShader(programId, vertexShaderId);
		gl.AttachShader(programId, fragmentShaderId);
		gl.LinkProgram(programId);

		gl.DetachShader(programId, vertexShaderId);
		gl.DetachShader(programId, fragmentShaderId);
		gl.DeleteShader(vertexShaderId);
		gl.DeleteShader(fragmentShaderId);

		var projectionLocation = gl.GetUniformLocation(programId, "uProjection");

		return new QuadShader(programId, projectionLocation);
	}


	private uint CompileSource(ShaderType shaderType, Guid assetId)
	{
		uint shaderId = gl.CreateShader(shaderType);
		var sourceBytes = assetProvider.GetData(assetId);
		var source = Encoding.UTF8.GetString(sourceBytes);
		gl.ShaderSource(shaderId, source);
		gl.CompileShader(shaderId);

		gl.GetShader(shaderId, ShaderParameterName.CompileStatus, out int success);
		if (success != 0) return shaderId;

		var shaderInfoLog = gl.GetShaderInfoLog(shaderId);
		throw new Exception($"Shader compile error: {shaderInfoLog}");
	}
}

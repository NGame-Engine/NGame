using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Common;



internal class QuadShader(uint programId, int projectionLocation)
{
	public uint ProgramId { get; } = programId;
	public int ProjectionLocation { get; } = projectionLocation;
}



internal class QuadShaderFactory(ShaderApi shaderApi) : IFactory<QuadShader>
{
	public QuadShader Create()
	{
		var vertexSource = Resources.VertexShader.GetUtf8String();
		var fragmentSource = Resources.FragmentShader.GetUtf8String();
		uint programId = shaderApi.CompileShader(vertexSource, fragmentSource);

		var projectionLocation =
			shaderApi.GetUniformLocation(programId, "uProjection");

		return new QuadShader(programId, projectionLocation);
	}
}

using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Apis;



internal static class ShaderCompiler
{
	public static uint Compile(
		GlApi lowLevel,
		GlDialect dialect,
		string shaderName,
		params (string Name, uint Binding)[] uniformBlocks
	)
	{
		var vertexSource = ShaderSources.Load(
			dialect,
			$"{shaderName}.vert",
			ShaderType.VertexShader
		);
		var fragmentSource = ShaderSources.Load(
			dialect,
			$"{shaderName}.frag",
			ShaderType.FragmentShader
		);

		var vertexShaderId = CompileSource(
			lowLevel,
			ShaderType.VertexShader,
			vertexSource
		);

		uint fragmentShaderId;
		try
		{
			fragmentShaderId = CompileSource(
				lowLevel,
				ShaderType.FragmentShader,
				fragmentSource
			);
		}
		catch
		{
			lowLevel.DeleteShader(vertexShaderId);
			throw;
		}

		var programId = lowLevel.CompileShader(vertexShaderId, fragmentShaderId);
		var error = lowLevel.GetProgramError(programId);
		if (error != "")
		{
			lowLevel.DeleteProgram(programId);
			throw new InvalidOperationException(
				$"Unable to link shader program '{shaderName}': {error}"
			);
		}

		foreach (var (name, binding) in uniformBlocks)
		{
			var blockIndex = lowLevel.GetUniformBlockIndex(programId, name);
			if (blockIndex == uint.MaxValue)
			{
				lowLevel.DeleteProgram(programId);
				throw new InvalidOperationException(
					$"Uniform block '{name}' was not found in shader '{shaderName}'."
				);
			}

			lowLevel.BindUniformBlock(programId, blockIndex, binding);
		}

		return programId;
	}


	private static uint CompileSource(
		GlApi lowLevel,
		ShaderType shaderType,
		string source
	)
	{
		var shaderId = lowLevel.CompileShaderSource(shaderType, source);
		var error = lowLevel.GetShaderError(shaderId);
		if (error == "") return shaderId;

		lowLevel.DeleteShader(shaderId);
		throw new InvalidOperationException(
			$"Unable to compile {shaderType} shader: {error}"
		);
	}
}

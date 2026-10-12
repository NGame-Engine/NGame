using System.Text;
using NGame.Assets;
using NGame.Engine;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpriteSystemFactory(
	IEcs ecs,
	GL gl,
	IAssetProvider assetProvider,
	TextureRegistry textureRegistry
) : IFactory<SpriteSystem>
{
	public unsafe SpriteSystem Create()
	{
		var vertexArray = gl.GenVertexArray();
		gl.BindVertexArray(vertexArray);

		float[] vertices =
		[
			0f, 0f, 0f,
			1f, 1f, 0f,
			0f, 1f, 0f,
			1f, 0f, 0f,
		];


		var vertexBuffer = gl.GenBuffer();
		gl.BindBuffer(BufferTargetARB.ArrayBuffer, vertexBuffer);

		fixed (float* buf = vertices)
		{
			gl.BufferData(
				BufferTargetARB.ArrayBuffer,
				(nuint)(vertices.Length * sizeof(float)),
				buf,
				BufferUsageARB.StaticDraw
			);
		}

		uint[] indices =
		[
			0U, 1U, 2U,
			3U, 1U, 0U
		];

		var elementBuffer = gl.GenBuffer();
		{
			gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, elementBuffer);
		}

		fixed (uint* buf = indices)
		{
			gl.BufferData(
				BufferTargetARB.ElementArrayBuffer,
				(nuint)(indices.Length * sizeof(uint)),
				buf,
				BufferUsageARB.StaticDraw
			);
		}


		var vertexShaderBytes = assetProvider.GetData(
			Guid.Parse("ecff4ed9-4800-445f-9e82-f0a1a1b1c56f"));
		var vertexShaderCode = Encoding.UTF8.GetString(vertexShaderBytes);

		var vertexShader = gl.CreateShader(ShaderType.VertexShader);
		gl.ShaderSource(vertexShader, vertexShaderCode);

		gl.CompileShader(vertexShader);

		gl.GetShader(vertexShader, ShaderParameterName.CompileStatus, out var vStatus);
		if (vStatus != (int)GLEnum.True)
			throw new Exception("Vertex shader failed to compile: " +
								gl.GetShaderInfoLog(vertexShader));


		var fragmentShaderBytes = assetProvider.GetData(
			Guid.Parse("d244aab6-9105-4658-ab92-1e9e8e398946"));
		var fragmentShaderCode = Encoding.UTF8.GetString(fragmentShaderBytes);

		var fragmentShader = gl.CreateShader(ShaderType.FragmentShader);
		gl.ShaderSource(fragmentShader, fragmentShaderCode);

		gl.CompileShader(fragmentShader);

		gl.GetShader(fragmentShader, ShaderParameterName.CompileStatus, out var fStatus);
		if (fStatus != (int)GLEnum.True)
		{
			throw new Exception("Fragment shader failed to compile: " +
								gl.GetShaderInfoLog(fragmentShader));
		}


		var program = gl.CreateProgram();

		gl.AttachShader(program, vertexShader);
		gl.AttachShader(program, fragmentShader);

		gl.LinkProgram(program);

		gl.GetProgram(program, ProgramPropertyARB.LinkStatus, out var lStatus);
		if (lStatus != (int)GLEnum.True)
		{
			throw new Exception(
				"Program failed to link: " + gl.GetProgramInfoLog(program));
		}

		gl.DetachShader(program, vertexShader);
		gl.DetachShader(program, fragmentShader);
		gl.DeleteShader(vertexShader);
		gl.DeleteShader(fragmentShader);

		var startIndexLocation = gl.GetUniformLocation(program, "startIndex");
		if (startIndexLocation == -1)
		{
			throw new Exception("startIndex uniform not found on shader.");
		}

		const uint stride = 3 * sizeof(float);

		const uint positionLoc = 0U;
		gl.EnableVertexAttribArray(positionLoc);
		gl.VertexAttribPointer(
			positionLoc,
			3,
			VertexAttribPointerType.Float,
			false,
			stride,
			(void*)0
		);


		var instancesBuffer = gl.GenBuffers(1U);


		return new SpriteSystem(
			ecs,
			gl,
			vertexArray,
			vertexBuffer,
			(uint)indices.Length,
			elementBuffer,
			instancesBuffer,
			program,
			startIndexLocation,
			textureRegistry
		);
	}
}

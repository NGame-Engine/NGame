using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class SpriteApi(
	GL gl,
	LowLevelCalls lowLevelCalls,
	BufferApi bufferApi,
	uint vertexArray,
	uint vertexBuffer,
	uint indicesLength,
	uint elementBuffer,
	uint instancesBuffer,
	uint program,
	int startIndexLocation
)
{
	public void DrawSprites(ReadOnlySpan<GpuSprite> sprites)
	{
		if (sprites.Length == 0) return;

		lowLevelCalls.EnableDefaultBlending();
		lowLevelCalls.BindVertexArray(vertexArray);
		lowLevelCalls.UseProgram(program);

		bufferApi.SetBufferData(BufferTarget.Storage, instancesBuffer, sprites);
		lowLevelCalls.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 1u,
			instancesBuffer);


		var startIndex = 0;
		var spriteSetLength = 1;
		var textureId = sprites[0].TextureId;
		for (var index = 1; index < sprites.Length; index++)
		{
			var loopTextureId = sprites[index].TextureId;

			if (loopTextureId == textureId)
			{
				spriteSetLength++;
				continue;
			}

			DrawSprites(textureId, startIndex, spriteSetLength);
			startIndex = index;
			spriteSetLength = 1;
			textureId = loopTextureId;
		}

		DrawSprites(textureId, startIndex, spriteSetLength);
	}


	private void DrawSprites(uint textureId, int startIndex, int spriteSetLength)
	{
		lowLevelCalls.BindTexture(textureId);
		gl.Uniform1(startIndexLocation, startIndex);

		gl.DrawElementsInstanced(
			PrimitiveType.Triangles,
			indicesLength,
			DrawElementsType.UnsignedInt,
			new ReadOnlySpan<int>(),
			(uint)spriteSetLength
		);
	}


	public void Destroy()
	{
		gl.DeleteBuffer(instancesBuffer);
		gl.DeleteBuffer(vertexBuffer);
		gl.DeleteBuffer(elementBuffer);
		gl.DeleteVertexArray(vertexArray);
		gl.DeleteProgram(program);
	}
}

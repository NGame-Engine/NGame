using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class SpriteApi(
	GL gl,
	TextureApi textureApi,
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

		gl.Enable(EnableCap.Blend);
		gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

		gl.BindVertexArray(vertexArray);
		gl.UseProgram(program);

		bufferApi.SetBufferData(BufferTarget.Storage, instancesBuffer, sprites);
		gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 1, instancesBuffer);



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
		textureApi.BindTexture(textureId);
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

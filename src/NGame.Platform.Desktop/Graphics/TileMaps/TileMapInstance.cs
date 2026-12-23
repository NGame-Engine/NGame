using System.Numerics;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal class TileMapInstance(
	LowLevelCalls lowLevelCalls,
	GlBuffer tileMapBuffer,
	TextureKey textureKey,
	uint vertexArray,
	GlVertexBuffer tileBuffer,
	uint program
)
{
	public void UploadTransform(in Matrix4x4 worldMatrix) =>
		tileMapBuffer.UpdateData([worldMatrix]);


	public void Draw()
	{
		lowLevelCalls.BindVertexArray(vertexArray);
		lowLevelCalls.BindTexture(textureKey.Handle);
		tileMapBuffer.BindBufferBase(1u);
		tileBuffer.BindVertexBuffer();
		lowLevelCalls.DrawTrianglesInstanced(0, 4u, (uint)tileBuffer.Count);
	}


	public void Destroy()
	{
		lowLevelCalls.DeleteProgram(program);
		tileBuffer.Delete();
		lowLevelCalls.DeleteVertexArray(vertexArray);
		tileMapBuffer.Delete();
	}
}

using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



public class TileMapInstance(
	LowLevelCalls lowLevelCalls,
	GlBuffer tileMapBuffer,
	TextureKey textureKey,
	uint vertexArray,
	GlVertexBuffer tileBuffer,
	uint program
)
{
	public void Draw(in Transform transform)
	{
		lowLevelCalls.BindVertexArray(vertexArray);
		lowLevelCalls.BindTexture(textureKey.Handle);
		tileMapBuffer.UpdateData([transform.WorldMatrix]);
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

using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics;



public class GlobalDataBuffer(uint bufferId, IGraphicsApi graphicsApi)
{
	public static GlobalDataBuffer Create(IGraphicsApi graphicsApi)
	{
		var bufferId = graphicsApi.CreateBuffer(
			BufferTarget.Storage, new SceneBufferObject[1]);

		return new GlobalDataBuffer(bufferId, graphicsApi);
	}


	internal void UpdateData(SceneBufferObject sceneBufferObject)
	{
		graphicsApi.UpdateBuffer(BufferTarget.Storage, bufferId, [sceneBufferObject]);
		graphicsApi.UseBuffer(BufferTarget.Storage, bufferId);
	}
}

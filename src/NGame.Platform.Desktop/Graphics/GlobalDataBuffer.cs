using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics;



public class GlobalDataBufferFactory(BufferApi bufferApi) : IFactory<GlobalDataBuffer>
{
	public GlobalDataBuffer Create()
	{
		var bufferId = bufferApi.CreateBuffer(
			BufferTarget.Storage, new SceneBufferObject[1]);

		return new GlobalDataBuffer(bufferId, bufferApi);
	}
}



public class GlobalDataBuffer(uint bufferId, BufferApi bufferApi)
{
	internal void UpdateData(SceneBufferObject sceneBufferObject)
	{
		bufferApi.UpdateBuffer(BufferTarget.Storage, bufferId, [sceneBufferObject]);
		bufferApi.BindBufferBase(BufferTarget.Storage, 0u, bufferId);
	}
}

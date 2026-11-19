using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics;



public class GlobalDataBufferFactory(
	GL gl, 
	BufferApi bufferApi
) : IFactory<GlobalDataBuffer>
{
	public  GlobalDataBuffer Create()
	{
		var bufferId = bufferApi.CreateBuffer(
			BufferTarget.Storage, new SceneBufferObject[1]);

		return new GlobalDataBuffer(bufferId, gl, bufferApi);
	}
}
	
	

public class GlobalDataBuffer(
	uint bufferId,
	GL gl,
	BufferApi bufferApi
)
{
	internal void UpdateData(SceneBufferObject sceneBufferObject)
	{
		bufferApi.UpdateBuffer(BufferTarget.Storage, bufferId, [sceneBufferObject]);
		gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 0u, bufferId);
	}
}

using System.Numerics;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics;



public class GlobalDataBufferFactory(LowLevelCalls lowLevelCalls)
	: IFactory<GlobalDataBuffer>
{
	public GlobalDataBuffer Create()
	{
		var glBuffer =
			GlBuffer.Create(
				lowLevelCalls,
				BufferTargetARB.UniformBuffer,
				BufferUsageARB.DynamicDraw,
				[new SceneBufferObject()]
			);

		return new GlobalDataBuffer(glBuffer);
	}
}



public class GlobalDataBuffer(GlBuffer glBuffer)
{
	private SceneBufferObject _sceneBufferObject;

	internal ScreenRectangle CameraAabb { get; private set; }


	internal void UpdateData(Matrix4x4 cameraMatrix, ScreenRectangle cameraAabb)
	{
		_sceneBufferObject.cameraTransform = cameraMatrix;
		CameraAabb = cameraAabb;

		glBuffer.UpdateData([_sceneBufferObject]);
		glBuffer.BindBufferBase(0u);
	}


	public void Destroy()
	{
		glBuffer.Delete();
	}
}

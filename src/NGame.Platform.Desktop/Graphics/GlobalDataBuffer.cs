using System.Numerics;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics;



internal class GlobalDataBufferFactory(LowLevelCalls lowLevelCalls)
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



internal class GlobalDataBuffer(GlBuffer glBuffer)
{
	private SceneBufferObject _sceneBufferObject;

	internal Matrix4x4 CameraView { get; private set; }
	internal Matrix4x4 CameraViewProjection { get; private set; } = Matrix4x4.Identity;
	internal Frustum CameraFrustum { get; private set; }


	internal void UpdateData(
		Matrix4x4 viewMatrix,
		Matrix4x4 viewProjection,
		Frustum cameraFrustum
	)
	{
		_sceneBufferObject.CameraTransform = viewProjection;
		CameraView = viewMatrix;
		CameraViewProjection = viewProjection;
		CameraFrustum = cameraFrustum;

		glBuffer.UpdateData([_sceneBufferObject]);
		glBuffer.BindBufferBase(0u);
	}


	public void Destroy()
	{
		glBuffer.Delete();
	}
}

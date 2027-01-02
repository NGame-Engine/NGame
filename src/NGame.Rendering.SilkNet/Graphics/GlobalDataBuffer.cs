using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Rendering.SilkNet.Apis;
using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Graphics;



internal sealed class GlobalDataBuffer
{
	private readonly GlApi _lowLevel;
	private readonly uint _buffer;
	private SceneBufferObject _sceneBufferObject;


	public GlobalDataBuffer(GlApi lowLevel)
	{
		_lowLevel = lowLevel;
		_buffer = lowLevel.CreateBuffer(
			[new SceneBufferObject()],
			BufferTargetARB.UniformBuffer,
			BufferUsageARB.DynamicDraw
		);
	}


	public void Update(Matrix4x4 cameraViewProjection)
	{
		_sceneBufferObject.CameraTransform = cameraViewProjection;

		_lowLevel.UpdateBuffer(_buffer, [_sceneBufferObject], BufferTargetARB.UniformBuffer);
		_lowLevel.BindBufferBase(BufferTargetARB.UniformBuffer, 0u, _buffer);
	}


	public void Destroy() => _lowLevel.DeleteBuffer(_buffer);



	[StructLayout(LayoutKind.Sequential)]
	private struct SceneBufferObject
	{
		public Matrix4x4 CameraTransform;
	}
}

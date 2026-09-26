using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics;



public class GlobalDataBuffer(uint bufferId)
{
	public static GlobalDataBuffer Create(GL gl)
	{
		var bufferId = gl.GenBuffers(1U);
		return new GlobalDataBuffer(bufferId);
	}


	public void BindBufferBase(GL gl) =>
		gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 0, bufferId);


	internal void UpdateData(GL gl, SceneBufferObject sceneBufferObject)
	{
		gl.BindBuffer(BufferTargetARB.ShaderStorageBuffer, bufferId);

		gl.BufferData(
			BufferTargetARB.ShaderStorageBuffer,
			[sceneBufferObject],
			BufferUsageARB.DynamicDraw
		);
	}
}

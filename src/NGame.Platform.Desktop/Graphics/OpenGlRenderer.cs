using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics;



internal sealed class OpenGlRenderer(GL gl, GlobalDataBuffer globalDataBuffer)
{
	private readonly List<IPipeline> _pipelines = [];


	public void AddPipeline(IPipeline pipeline) => _pipelines.Add(pipeline);


	public void Render()
	{
		gl.Clear(ClearBufferMask.ColorBufferBit);
		globalDataBuffer.BindBufferBase(gl);

		foreach (var pipeline in _pipelines)
		{
			pipeline.Render();
		}
	}


	public void Destroy()
	{
		foreach (var pipeline in _pipelines)
		{
			pipeline.Destroy();
		}
	}
}

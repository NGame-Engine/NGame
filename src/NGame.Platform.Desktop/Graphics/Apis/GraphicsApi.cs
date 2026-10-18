using System.Drawing;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public partial class GraphicsApi(GL gl) : IGraphicsApi
{
	public void SetViewPort(Rectangle rectangle) => gl.Viewport(rectangle);

	public void ClearScreen() => gl.Clear(ClearBufferMask.ColorBufferBit);

	public void EnableScissor() => gl.Enable(EnableCap.ScissorTest);
	public void DisableScissor() => gl.Disable(EnableCap.ScissorTest);


	public void EnableBlend()
	{
		gl.Enable(EnableCap.Blend);
		gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
	}


	public void Scissor(int x, int y, int width, int height) =>
		gl.Scissor(x, y, (uint)width, (uint)height);
}

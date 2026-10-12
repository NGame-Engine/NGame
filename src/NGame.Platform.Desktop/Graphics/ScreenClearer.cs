using NGame.UpdateLoop;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics;



public class ScreenClearer(GL gl) : IUpdateable
{
	public void Update()
	{
		gl.Clear(ClearBufferMask.ColorBufferBit);
	}
}

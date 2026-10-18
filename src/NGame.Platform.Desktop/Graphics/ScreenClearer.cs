using NGame.Platform.Desktop.Graphics.Apis;
using NGame.UpdateLoop;

namespace NGame.Platform.Desktop.Graphics;



public class ScreenClearer(IGraphicsApi graphicsApi) : IUpdateable
{
	public void Update()
	{
		graphicsApi.ClearScreen();
	}
}

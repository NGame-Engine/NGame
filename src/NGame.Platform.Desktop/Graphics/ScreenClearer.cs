using NGame.Platform.Desktop.Graphics.Apis;
using NGame.UpdateLoop;

namespace NGame.Platform.Desktop.Graphics;



public class ScreenClearer(LowLevelCalls lowLevelCalls) : IUpdateable
{
	public void Update()
	{
		lowLevelCalls.ClearScreen();
	}
}

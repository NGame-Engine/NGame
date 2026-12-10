using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Gui;
using NGame.Platform.Desktop.Graphics.Sprites;
using NGame.Platform.Desktop.Graphics.Texts;
using NGame.Platform.Desktop.Graphics.TileMaps;
using NGame.UpdateLoop;

namespace NGame.Platform.Desktop.Graphics;



internal class RenderSystem(
	LowLevelCalls lowLevelCalls,
	CameraUpdater cameraUpdater,
	TileMapSystem tileMapSystem,
	SpriteSystem spriteSystem,
	GuiRendererSystem guiRendererSystem,
	TextSystem textSystem
) : IUpdateable
{
	public void Update()
	{
		lowLevelCalls.ClearScreen();
		cameraUpdater.Update();
		tileMapSystem.Update();
		spriteSystem.Update();
		guiRendererSystem.Update();
		textSystem.Update();
	}


	public void Destroy()
	{
		guiRendererSystem.Destroy();
		spriteSystem.Destroy();
		tileMapSystem.Destroy();
	}
}

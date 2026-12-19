using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Gui;
using NGame.Platform.Desktop.Graphics.Sprites;
using NGame.Platform.Desktop.Graphics.Texts;
using NGame.Platform.Desktop.Graphics.TileMaps;

namespace NGame.Platform.Desktop.Graphics;



internal class RenderSystem(
	LowLevelCalls lowLevelCalls,
	CameraUpdater cameraUpdater,
	TileMapSystem tileMapSystem,
	SpriteSystem spriteSystem,
	GuiRendererSystem guiRendererSystem,
	TextSystem textSystem
)
{
	public void Draw()
	{
		lowLevelCalls.ClearScreen();
		cameraUpdater.Update();
		tileMapSystem.Draw();
		spriteSystem.Draw();
		guiRendererSystem.Draw();
		textSystem.Draw();
	}


	public void Destroy()
	{
		guiRendererSystem.Destroy();
		spriteSystem.Destroy();
		tileMapSystem.Destroy();
	}
}

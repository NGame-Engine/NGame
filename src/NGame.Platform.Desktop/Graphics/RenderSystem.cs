using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Gui;
using NGame.Platform.Desktop.Graphics.Rendering;
using NGame.Platform.Desktop.Graphics.Sprites;
using NGame.Platform.Desktop.Graphics.Texts;
using NGame.Platform.Desktop.Graphics.TileMaps;

namespace NGame.Platform.Desktop.Graphics;



internal class RenderSystem(
	LowLevelCalls lowLevelCalls,
	CameraUpdater cameraUpdater,
	TileMapPipeline tileMapPipeline,
	SpritePipeline spritePipeline,
	GuiRendererSystem guiRendererSystem,
	TextSystem textSystem
)
{
	private readonly RenderList _renderList = new(2);
	private readonly IRenderPipeline[] _pipelines = [tileMapPipeline, spritePipeline];


	public void Draw()
	{
		lowLevelCalls.ClearScreen();
		cameraUpdater.Update();

		_renderList.BeginFrame();
		for (var i = 0; i < _pipelines.Length; i++)
		{
			_renderList.BeginPipeline(i);
			_pipelines[i].Collect(_renderList);
		}

		_renderList.SortAndGroup();

		for (var i = 0; i < _pipelines.Length; i++)
		{
			_pipelines[i].Prepare(_renderList.GetPipelineItems(i));
		}

		foreach (var run in _renderList.Runs)
		{
			var items = _renderList.Items.Slice(run.Start, run.Count);
			_pipelines[run.PipelineIndex].DrawRun(items);
		}

		guiRendererSystem.Draw();
		textSystem.Draw();
	}


	public void Destroy()
	{
		guiRendererSystem.Destroy();
		foreach (var pipeline in _pipelines)
		{
			pipeline.Destroy();
		}
	}
}

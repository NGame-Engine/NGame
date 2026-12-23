using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Gui;
using NGame.Platform.Desktop.Graphics.Rendering;
using NGame.Platform.Desktop.Graphics.Sprites;
using NGame.Platform.Desktop.Graphics.Texts;
using NGame.Platform.Desktop.Graphics.TileMaps;
using NGame.Rendering;

namespace NGame.Platform.Desktop.Graphics;



internal class RenderSystem(
		LowLevelCalls lowLevelCalls,
		CameraUpdater cameraUpdater,
		TileMapPipeline tileMapPipeline,
		SpritePipeline spritePipeline,
		TrianglePipeline trianglePipeline,
		GuiRendererSystem guiRendererSystem,
		TextSystem textSystem,
		IEnumerable<IRenderPass> renderPasses
)
{
	private readonly RenderList _renderList = new(3);
	private readonly IRenderPipeline[] _pipelines =
			[tileMapPipeline, spritePipeline, trianglePipeline];
	private readonly IRenderPass[] _renderPasses = renderPasses.ToArray();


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

		var trianglePipelineIndex = Array.IndexOf(_pipelines, trianglePipeline);
		_renderList.BeginPipeline(trianglePipelineIndex);
		var renderFrame = new RenderFrame(
				_renderList,
				trianglePipeline,
				lowLevelCalls.ViewportSize
		);
		foreach (var renderPass in _renderPasses)
		{
			renderPass.Collect(renderFrame);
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

		foreach (var renderPass in _renderPasses)
		{
			if (renderPass is IDisposable disposable) disposable.Dispose();
		}
	}
}

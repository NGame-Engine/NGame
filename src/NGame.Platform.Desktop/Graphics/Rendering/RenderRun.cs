namespace NGame.Platform.Desktop.Graphics.Rendering;



internal readonly record struct RenderRun(
	int PipelineIndex,
	int Start,
	int Count
);

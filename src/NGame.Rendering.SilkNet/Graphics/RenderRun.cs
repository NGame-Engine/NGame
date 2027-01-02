namespace NGame.Rendering.SilkNet.Graphics;



internal readonly record struct RenderRun(
	int PipelineIndex,
	int Start,
	int Count
);

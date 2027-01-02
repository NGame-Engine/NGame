namespace NGame.Rendering.Vulkan.Graphics;



internal readonly record struct RenderRun(
	int PipelineIndex,
	int Start,
	int Count
);


namespace NGame.Platform.Desktop.Graphics.Rendering;



internal interface IRenderPipeline
{
	void Collect(RenderList renderList);
	void Prepare(ReadOnlySpan<RenderItem> items);
	void DrawRun(ReadOnlySpan<RenderItem> items);
	void Destroy();
}

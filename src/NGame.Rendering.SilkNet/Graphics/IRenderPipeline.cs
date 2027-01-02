namespace NGame.Rendering.SilkNet.Graphics;



internal interface IRenderPipeline
{
	void BeginFrame();
	void Prepare(ReadOnlySpan<RenderItem> items, in RenderView view);
	void DrawRun(ReadOnlySpan<RenderItem> items);
	void Destroy();
}

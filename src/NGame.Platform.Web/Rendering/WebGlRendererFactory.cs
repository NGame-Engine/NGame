using NGame.Engine;

namespace NGame.Platform.Web.Rendering;



internal sealed class WebGlRendererFactory(
	WebGlRendererOptions options
) : IFactory<WebGlRenderer>
{
	public WebGlRenderer Create()
	{
		var renderer = new WebGlRenderer(options);
		renderer.Initialize();
		return renderer;
	}
}

using NGame.Engine;
using NGame.Rendering.SilkNet;
using Silk.NET.Core.Contexts;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



internal sealed class SilkNetRendererFactory(IView view) : IFactory<SilkNetRenderer>
{
	public SilkNetRenderer Create()
	{
		var contextSource = view as IGLContextSource
			?? throw new InvalidOperationException(
				"The window does not expose an OpenGL context."
			);
		var context = contextSource.GLContext
			?? throw new InvalidOperationException(
				"The window has no OpenGL context."
			);

		context.MakeCurrent();

		var renderer = new SilkNetRenderer(
			new SilkNetRendererOptions
			{
				GetProcAddress = name => context.GetProcAddress(name),
			}
		);
		renderer.Initialize();
		return renderer;
	}
}

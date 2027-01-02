using Microsoft.Extensions.Options;
using NGame.Engine;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop;



public class ViewFactory(IOptions<WindowSettings> windowOptions) : IFactory<IView>
{
	/// <summary>
	/// OpenGL ES 3.0 is the shared renderer baseline.
	/// </summary>
	private static readonly APIVersion ApiVersion = new(3, 0);


	public IView Create()
	{
		var windowSettings = windowOptions.Value;

		var options = WindowOptions.Default;

		options.API =
			new GraphicsAPI(
				ContextAPI.OpenGLES,
				ContextProfile.Core,
				ContextFlags.ForwardCompatible,
				ApiVersion
			);

		options.Title = windowSettings.Title;
		options.Size = windowSettings.StartSize;

		var view = Window.Create(options);
		view.Initialize();

		return view;
	}
}

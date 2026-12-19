using Microsoft.Extensions.Options;
using NGame.Engine;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop;



public class ViewFactory(IOptions<WindowSettings> windowOptions) : IFactory<IView>
{
	/// <summary>
	/// OpenGL ES 3.1 allows the much more efficient
	/// glDrawElementsIndirect and glDrawElementsInstanced,
	/// 
	/// is supported on Windows drivers for Intel,
	/// https://community.intel.com/t5/Graphics/OpenGL-ES-3-2-support-on-Windows/m-p/1642305
	///
	/// and is supported on >90% of Android devices.
	/// https://developer.android.com/about/dashboards/
	/// </summary>
	private static readonly APIVersion ApiVersion = new(3, 1);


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

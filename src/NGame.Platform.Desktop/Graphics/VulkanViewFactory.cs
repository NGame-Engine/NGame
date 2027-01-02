using Microsoft.Extensions.Options;
using NGame.Engine;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



internal sealed class VulkanViewFactory(IOptions<WindowSettings> windowOptions)
	: IFactory<IView>
{
	public IView Create()
	{
		var windowSettings = windowOptions.Value;

		var options = WindowOptions.DefaultVulkan;
		options.Title = windowSettings.Title;
		options.Size = windowSettings.StartSize;

		var view = Window.Create(options);
		view.Initialize();
		return view;
	}
}

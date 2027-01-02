using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Platform.Desktop.Audio;
using NGame.Platform.Desktop.Graphics;
using NGame.Platform.Desktop.Inputs;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop;



public static class NGameDesktopPlatformSetup
{
	public static IHostApplicationBuilder AddNGameDesktopPlatform(
		this IHostApplicationBuilder builder
	) =>
		builder
			.AddDesktopInput()
			.AddDesktopGraphics()
			.AddOpenAlAudio();



	extension(IHost app)
	{
		public void RunDesktopPlatform()
		{
			var view = app.Services.GetRequiredService<IView>();
			view.Run();
		}
	}
}

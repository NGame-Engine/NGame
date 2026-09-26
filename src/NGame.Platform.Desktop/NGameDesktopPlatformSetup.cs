using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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
			.AddOpenGl2D();


	extension(IHost app)
	{
		public IHost UseNGameDesktopPlatform()
		{
			return app
				.UseDesktopInput()
				.UseOpenGl2D();
		}


		public void RunDesktopPlatform()
		{
			var view = app.Services.GetRequiredService<IView>();
			view.Run();
		}
	}
}

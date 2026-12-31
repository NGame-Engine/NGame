using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;

namespace NGame.Platform.Desktop.Inputs;



public static class DesktopInputInstaller
{
	public static IHostApplicationBuilder AddDesktopInput(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<InputContextWrapper>();
		builder.Services.AddSingleton<IClipboard, DesktopClipboard>();
		builder.Services.AddFactory<DesktopInputSource, DesktopInputSourceFactory>();

		return builder;
	}


	public static IHost UseDesktopInput(this IHost app)
	{
		_ = app.Services.GetRequiredService<DesktopInputSource>();

		return app;
	}
}

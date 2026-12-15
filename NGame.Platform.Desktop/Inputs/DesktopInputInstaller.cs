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

		builder.Services
			.AddFactory<DesktopRawInputRaiser, DesktopRawInputRaiserFactory>();

		builder.Services.AddFactory<StaticInputListener, StaticInputListenerFactory>();

		builder.Services.AddSingleton<IStaticInputListener>(services =>
			services.GetRequiredService<StaticInputListener>()
		);

		return builder;
	}


	public static IHost UseDesktopInput(this IHost app)
	{
		return app.UseUpdateable<StaticInputListener>();
	}
}

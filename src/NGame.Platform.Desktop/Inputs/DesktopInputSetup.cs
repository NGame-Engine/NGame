using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;

namespace NGame.Platform.Desktop.Inputs;



public static class DesktopInputSetup
{
	public static IHostApplicationBuilder AddDesktopInput(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<InputContextWrapper>();

		builder.Services.AddTransient<DesktopRawInputRaiserFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<DesktopRawInputRaiserFactory>().Create());

		builder.Services.AddTransient<StaticInputListenerFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<StaticInputListenerFactory>().Create());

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

using Microsoft.Extensions.DependencyInjection;

namespace NGame.Editor.App.NGameAvalonia;



public class ServiceSetup<TService>(
	IAvaloniaApp avaloniaApp,
	TService service
)
	where TService : notnull
{
	public IAvaloniaApp AvaloniaApp { get; } = avaloniaApp;
	public TService Service { get; } = service;
}



public static class ServiceSetupExtensions
{
	public static ServiceSetup<TService> SetUpService<TService>(this IAvaloniaApp app)
		where TService : notnull
	{
		var service = app.Services.GetRequiredService<TService>();
		return new ServiceSetup<TService>(app, service);
	}
}

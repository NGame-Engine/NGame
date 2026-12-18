using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Windows.SolutionEditor;

namespace NGameEditor.App.Backends;



public static class BackendInstaller
{
	public static IHostApplicationBuilder AddBackend(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<IBackendApiUpdater, BackendApiUpdater>();
		builder.Services.AddSingleton<IBackendRunner, BackendRunner>();

		return builder;
	}


	public static IAvaloniaApp UseBackend(this IAvaloniaApp app)
	{
		app
			.SetUpService<IBackendApiUpdater>()
			.WhenSolutionOpened(x => x.StartWatchingSolution);

		return app;
	}
}

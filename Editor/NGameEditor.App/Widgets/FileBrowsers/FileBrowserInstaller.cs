using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using NGameEditor.App.Widgets.FileBrowsers.Views;
using NGameEditor.App.Widgets.UserLayouts;
using NGameEditor.App.Windows.ProjectEditor;

namespace NGameEditor.App.Widgets.FileBrowsers;



public static class FileBrowserSetup
{
	public static IHostApplicationBuilder AddFileBrowser(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<FileBrowserViewModel>();
		builder.AddView<FileBrowser, FileBrowserViewModel>();

		builder.Services.AddSingleton<DirectoryOverviewViewModel>();
		builder.AddView<DirectoryOverviewView, DirectoryOverviewViewModel>();
		builder.Services.AddSingleton<IDirectoryOverviewPresenter, DirectoryOverviewPresenter>();

		builder.Services.AddSingleton<DirectoryContentViewModel>();
		builder.AddView<DirectoryContentView, DirectoryContentViewModel>();
		builder.AddView<DirectoryContentItemView, DirectoryContentItemViewModel>();

		builder.Services.AddSingleton<IFileBrowserService, FileBrowserService>();

		builder.Services.AddTransient<DirectoryContentInitializer>();

		return builder;
	}


	public static IAvaloniaApp UseAssetFileOpener<TOpener>(
		this IAvaloniaApp app,
		string discriminator
	)
		where TOpener : IAssetFileOpener
	{
		var fileBrowserService = app.Services.GetRequiredService<IFileBrowserService>();
		var assetFileOpener = app.Services.GetRequiredService<TOpener>();
		fileBrowserService.AddAssetFileOpener(discriminator, assetFileOpener);
		return app;
	}


	public static IAvaloniaApp UseFileBrowser(this IAvaloniaApp app)
	{
		app.RegisterWidget<FileBrowserViewModel>();

		app
			.SetUpService<IFileBrowserService>()
			.WhenProjectOpened(x => x.ShowProject);

		app.Services.GetRequiredService<DirectoryContentInitializer>().Create();
		return app;
	}
}

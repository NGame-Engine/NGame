using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using NGameEditor.App.Widgets.FileBrowsers.Views;
using NGameEditor.App.Widgets.UserLayouts;
using NGameEditor.App.Windows.SolutionEditor;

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


	public static IAvaloniaApp UseAssetFileOpener<TAsset, TOpener>(this IAvaloniaApp app)
		where TAsset : Asset
		where TOpener : IAssetFileOpener
	{
		var fileBrowserService = app.Services.GetRequiredService<IFileBrowserService>();
		var discriminator = AssetAttribute.GetDiscriminator(typeof(TAsset));
		var assetFileOpener = app.Services.GetRequiredService<TOpener>();
		fileBrowserService.AddAssetFileOpener(discriminator, assetFileOpener);
		return app;
	}


	public static IAvaloniaApp UseFileBrowser(this IAvaloniaApp app)
	{
		app.RegisterWidget<FileBrowserViewModel>();

		app
			.SetUpService<IFileBrowserService>()
			.WhenSolutionOpened(x => x.ShowProject);

		app.Services.GetRequiredService<DirectoryContentInitializer>().Create();
		return app;
	}
}

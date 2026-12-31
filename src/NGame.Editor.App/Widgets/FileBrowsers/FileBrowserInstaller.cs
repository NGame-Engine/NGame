using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.UserLayouts;
using NGame.Editor.App.Windows.ProjectEditor;

namespace NGame.Editor.App.Widgets.FileBrowsers;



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
		builder.Services.AddSingleton<IFileOverwriteConfirmation, FileOverwriteConfirmation>();
		builder.Services.AddSingleton<IFileMoveBackConfirmation, FileMoveBackConfirmation>();
		builder.Services.AddSingleton<IFileBrowserDropService, FileBrowserDropService>();

		builder.Services.AddTransient<DirectoryContentInitializer>();

		return builder;
	}


	extension(IAvaloniaApp app)
	{
		public IAvaloniaApp UseAssetFileOpener<TOpener>(
			string discriminator
		)
			where TOpener : IAssetFileOpener
		{
			var fileBrowserService = app.Services.GetRequiredService<IFileBrowserService>();
			var assetFileOpener = app.Services.GetRequiredService<TOpener>();
			fileBrowserService.AddAssetFileOpener(discriminator, assetFileOpener);
			return app;
		}


		public IAvaloniaApp UseFileBrowser()
		{
			app.RegisterWidget<FileBrowserViewModel>();

			app
				.SetUpService<IFileBrowserService>()
				.WhenProjectOpened(x => x.ShowSolution);

			app.Services.GetRequiredService<DirectoryContentInitializer>().Create();
			return app;
		}
	}
}

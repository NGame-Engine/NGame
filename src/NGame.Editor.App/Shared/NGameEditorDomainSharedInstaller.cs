using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.EditorIcons;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Windows.Launcher;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;
using NGame.Editor.Core.Icons;

namespace NGame.Editor.App.Shared;



public static class NGameEditorDomainSharedInstaller
{
	public static IHostApplicationBuilder AddNGameEditorDomainShared(this IHostApplicationBuilder builder)
	{
		builder.Services.AddTransient<IDispatcher>(_ => Dispatcher.UIThread);
		builder.Services.AddTransient<IUiThreadDispatcher, UiThreadDispatcher>();

		builder.Services.AddTransient<ISpecialDirectoryProvider, SpecialDirectoryProvider>();

		builder.Services.AddSingleton<IAppWindowSwitcher, AppWindowSwitcher>();

		builder.Services.AddTransient<IFilePickerOpener, FilePickerOpener>();

		builder.Services.AddSingleton<IEditorIconImages, EditorIconImages>();
		builder.Services.AddSingleton<IEditorPreviewImages, EditorPreviewImages>();
		builder.Services.AddSingleton<
			IIconSetsPreferencesRepository,
			IconSetsPreferencesRepository>();

		return builder;
	}


	public static IAvaloniaApp UseNGameEditorDomainShared(this IAvaloniaApp app)
	{
		var appWindowSwitcher = app.Services.GetRequiredService<IAppWindowSwitcher>();
		var launcherWindow = app.Services.GetRequiredService<ILauncherWindow>();
		var projectEditorWindow = app.Services.GetRequiredService<IProjectEditorWindow>();
		appWindowSwitcher.SetUp(launcherWindow, projectEditorWindow);

		var iconLibrary = app.Services.GetRequiredService<IEditorIconLibrary>();
		var iconSetsPreferences =
			app.Services.GetRequiredService<IIconSetsPreferencesRepository>();
		iconLibrary.SetPreferredSourceOrder(iconSetsPreferences.Load());

		return app;
	}
}

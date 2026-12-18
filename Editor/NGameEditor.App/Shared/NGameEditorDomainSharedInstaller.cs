using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Windows.Launcher;
using NGameEditor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGameEditor.App.Shared;



public static class NGameEditorDomainSharedInstaller
{
	public static IHostApplicationBuilder AddNGameEditorDomainShared(this IHostApplicationBuilder builder)
	{
		builder.Services.AddTransient<IDispatcher>(_ => Dispatcher.UIThread);
		builder.Services.AddTransient<IUiThreadDispatcher, UiThreadDispatcher>();

		builder.Services.AddTransient<ISpecialDirectoryProvider, SpecialDirectoryProvider>();

		builder.Services.AddSingleton<IAppWindowSwitcher, AppWindowSwitcher>();

		builder.Services.AddTransient<IFilePickerOpener, FilePickerOpener>();

		return builder;
	}


	public static IAvaloniaApp UseNGameEditorDomainShared(this IAvaloniaApp app)
	{
		var appWindowSwitcher = app.Services.GetRequiredService<IAppWindowSwitcher>();
		var launcherWindow = app.Services.GetRequiredService<ILauncherWindow>();
		var projectEditorWindow = app.Services.GetRequiredService<IProjectEditorWindow>();
		appWindowSwitcher.SetUp(launcherWindow, projectEditorWindow);

		return app;
	}
}

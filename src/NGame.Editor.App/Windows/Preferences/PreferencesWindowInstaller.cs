using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.Windows.Preferences.PreferencesWindows;

namespace NGame.Editor.App.Windows.Preferences;



public static class PreferencesWindowInstaller
{
	public static void AddPreferencesWindow(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<IPreferencesWindow, PreferencesWindowContainer>();
	}
}

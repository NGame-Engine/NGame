using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.Windows.About.AboutWindows;

namespace NGame.Editor.App.Windows.About;



public static class AboutWindowInstaller
{
	public static void AddAboutWindow(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<AboutWindowViewModel>();
		builder.Services.AddSingleton<IAboutWindow, AboutWindowContainer>();
	}
}

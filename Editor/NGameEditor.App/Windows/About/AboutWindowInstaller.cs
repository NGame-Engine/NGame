using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.Windows.About.AboutWindows;

namespace NGameEditor.App.Windows.About;



public static class AboutWindowInstaller
{
	public static void AddAboutWindow(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<AboutWindowViewModel>();
		builder.Services.AddSingleton<IAboutWindow, AboutWindowContainer>();
	}
}

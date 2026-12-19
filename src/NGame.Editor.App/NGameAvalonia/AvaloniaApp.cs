using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.Editor.App.NGameAvalonia;



public interface IAvaloniaApp
{
	IHostEnvironment Environment { get; }
	IConfiguration Configuration { get; }
	IServiceProvider Services { get; }
}



public sealed class AvaloniaApp(
	AppBuilder appBuilder,
	IHostEnvironment environment,
	IConfiguration configuration,
	ServiceProvider services
) : IDisposable, IAvaloniaApp
{
	public IHostEnvironment Environment { get; } = environment;
	public IConfiguration Configuration { get; } = configuration;
	public IServiceProvider Services => services;


	public int Run(string[] args)
	{
		var application = appBuilder.Instance!;
		var applicationLifetime = application.ApplicationLifetime!;
		var lifetime = (ClassicDesktopStyleApplicationLifetime)applicationLifetime;
		return lifetime.Start(args);
	}


	void IDisposable.Dispose()
	{
		services.Dispose();
	}
}

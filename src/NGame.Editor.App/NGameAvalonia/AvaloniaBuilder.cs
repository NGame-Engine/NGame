using System;
using Avalonia;
using Avalonia.ReactiveUI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReactiveUI;
using Splat;
using Splat.Microsoft.Extensions.DependencyInjection;

namespace NGame.Editor.App.NGameAvalonia;



public static class AvaloniaBuilder
{
	public static HostApplicationBuilder Create()
	{
		var builder = Host.CreateApplicationBuilder();

		builder.Services.UseMicrosoftDependencyResolver();

		// These .InitializeX() methods will add ReactiveUI platform 
		// registrations to your container. They MUST be present if
		// you *override* the default Locator.
		Locator.CurrentMutable.InitializeSplat();
		Locator.CurrentMutable.InitializeReactiveUI();

		builder.Services.AddSingleton<IActivationForViewFetcher>(new AvaloniaActivationForViewFetcher());
		builder.Services.AddSingleton<IPropertyBindingHook>(new AutoDataTemplateBindingHook());
		RxApp.MainThreadScheduler = AvaloniaScheduler.Instance;

		return builder;
	}


	public static AvaloniaApp BuildAvaloniaApp(
		this HostApplicationBuilder builder,
		string[] args,
		Func<AppBuilder> buildAvaloniaApp
	)
	{
		// The standard builder.Build() method makes the ServiceCollection readonly,
		// which doesn't work with Avalonia DI. This is why we need to build the
		// ServiceProvider manually.
		var serviceProvider = builder.Services.BuildServiceProvider();

		serviceProvider.UseMicrosoftDependencyResolver();

		var appBuilder = buildAvaloniaApp();
		appBuilder.SetupWithClassicDesktopLifetime(args);

		return new AvaloniaApp(
			appBuilder,
			builder.Environment,
			builder.Configuration,
			serviceProvider
		);
	}
}

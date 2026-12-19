using System;
using Avalonia;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReactiveUI.Avalonia;
using Splat;
using Splat.Microsoft.Extensions.DependencyInjection;

namespace NGame.Editor.App.NGameAvalonia;



public static class AvaloniaBuilder
{
	public static HostApplicationBuilder Create()
	{
		var builder = Host.CreateApplicationBuilder();

		builder.Services.UseMicrosoftDependencyResolver();

		// Splat has to be initialized into the container explicitly, 
		// because the Microsoft DI container replaces the default Locator.
		// Nothing is registered without this call.
		Locator.CurrentMutable.InitializeSplat();

		return builder;
	}


	public static AvaloniaApp BuildAvaloniaApp(
		this HostApplicationBuilder builder,
		string[] args,
		Func<AppBuilder> buildAvaloniaApp
	)
	{
		var appBuilder = buildAvaloniaApp().UseReactiveUI(_ => { });
		appBuilder.SetupWithClassicDesktopLifetime(args);

		// ReactiveUI registers its services into the collection while Avalonia
		// starts up, and that only works while the collection is still mutable.
		// The provider is built afterwards and becomes the locator, so those
		// registrations resolve next to the editor's own services.
		var serviceProvider = builder.Services.BuildServiceProvider();
		serviceProvider.UseMicrosoftDependencyResolver();

		return new AvaloniaApp(
			appBuilder,
			builder.Environment,
			builder.Configuration,
			serviceProvider
		);
	}
}

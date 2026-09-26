using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Scenes;



public static class CameraInstaller
{
	public static IHostApplicationBuilder AddCamera(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<CameraSystem>();

		return builder;
	}


	public static IHost UseCamera(this IHost app) =>
		app.UseSystem<CameraSystem, Camera>();
}

using Android.Content.Res;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NGame.Platform.Android.Applications;
using NGame.Platform.Android.Audio;
using NGame.Platform.Android.Rendering;

namespace NGame.Platform.Android;



public static class NGameAndroidPlatformSetup
{
	public static IHostApplicationBuilder AddNGameAndroidPlatform(
		this IHostApplicationBuilder builder,
		AssetManager? assetManager
	)
	{
		builder.Environment.ContentRootFileProvider = new AndroidFileProvider(
			assetManager ?? throw new NullReferenceException()
		);

		builder
			.Configuration
			.AddJsonFile(
				builder.Environment.ContentRootFileProvider,
				"appsettings.json",
				false,
				false
			);

		builder.AddAppSettingsFromFileProvider();

		builder.Logging.AddAndroidLogger();
		builder.AddAndroidAudio();
		builder.AddAndroidOpenGl2D();

		return builder;
	}


	private static void AddAppSettingsFromFileProvider(
		this IHostApplicationBuilder builder
	)
	{
		builder
			.Configuration
			.AddJsonFile(
				builder.Environment.ContentRootFileProvider,
				"appsettings.json",
				false,
				false
			);
		builder
			.Configuration
			.AddJsonFile(
				builder.Environment.ContentRootFileProvider,
				$"appsettings{builder.Environment.EnvironmentName}.json",
				true,
				false
			);
	}
}

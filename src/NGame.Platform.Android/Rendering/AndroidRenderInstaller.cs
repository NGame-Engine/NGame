using Android.App;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Rendering;
using NGame.Rendering.SilkNet;

namespace NGame.Platform.Android.Rendering;



public static class AndroidRenderInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddAndroidOpenGl2D()
		{
			builder.Services.AddSingleton(
				_ => new SilkNetRenderer(
					new SilkNetRendererOptions
					{
						GetProcAddress = AndroidGlLoader.GetProcAddress,
					}
				)
			);
			builder.Services.AddSingleton<AndroidTextureFactorySwitcher>();
			builder.Services.AddSingleton(
				services => new RetainingTextureFactory(
					services.GetRequiredService<AndroidTextureFactorySwitcher>()
				)
			);
			builder.Services.AddSingleton<ITextureFactory>(
				services => services.GetRequiredService<RetainingTextureFactory>()
			);
			builder.Services.AddSingleton<ITextureImageDecoder, StbTextureImageDecoder>();
			builder.AddSceneRendering();
			builder.Services.AddSingleton<AndroidRenderHost>();

			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseAndroidOpenGl2D(Activity activity)
		{
			app.UseSceneRendering();
			app.Services.GetRequiredService<AndroidRenderHost>().Attach(activity);

			return app;
		}


		public IHost PauseAndroidRendering()
		{
			if (app.Services.GetService<AndroidRenderHost>() is { } renderHost)
			{
				renderHost.Pause();
			}

			return app;
		}


		public IHost ResumeAndroidRendering()
		{
			if (app.Services.GetService<AndroidRenderHost>() is { } renderHost)
			{
				renderHost.Resume();
			}

			return app;
		}
	}
}

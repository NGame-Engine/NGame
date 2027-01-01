using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Audio;
using NGame.Platform.Audio;

namespace NGame.Platform.Android.Audio;



public static class AndroidAudioInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddAndroidAudio()
		{
			builder.AddNGameAudioDecoding();
			builder.Services.AddSingleton<AndroidAudioBackend>();
			builder.Services.AddSingleton<IAudioBackend>(services =>
				services.GetRequiredService<AndroidAudioBackend>()
			);
			return builder.AddNGameAudio();
		}
	}



	extension(IHost app)
	{
		public IHost UseAndroidAudio() => app.UseNGameAudio();
	}
}



public static class AndroidAudioLifecycleExtensions
{
	extension(IHost app)
	{
		public IHost PauseAndroidAudio()
		{
			if (app.Services.GetService<IAudioBackend>() is AndroidAudioBackend backend)
			{
				backend.PauseFromActivity();
			}

			return app;
		}


		public IHost ResumeAndroidAudio()
		{
			if (app.Services.GetService<IAudioBackend>() is AndroidAudioBackend backend)
			{
				backend.ResumeFromActivity();
			}

			return app;
		}
	}
}

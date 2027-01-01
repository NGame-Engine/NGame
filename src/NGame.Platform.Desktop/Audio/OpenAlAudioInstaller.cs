using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Audio;
using NGame.Platform.Audio;

namespace NGame.Platform.Desktop.Audio;



public static class OpenAlAudioInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddOpenAlAudio()
		{
			builder.AddNGameAudioDecoding();
			builder.Services.AddSingleton<IAudioBackend, OpenAlAudioBackend>();
			return builder.AddNGameAudio();
		}
	}



	extension(IHost app)
	{
		public IHost UseOpenAlAudio() => app.UseNGameAudio();
	}
}

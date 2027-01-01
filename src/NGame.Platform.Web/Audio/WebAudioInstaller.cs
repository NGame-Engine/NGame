using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Audio;
using NGame.Platform.Audio;

namespace NGame.Platform.Web.Audio;



public static class WebAudioInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddWebAudio()
		{
			builder.AddNGameAudioDecoding();
			builder.Services.AddSingleton<IAudioBackend, WebAudioBackend>();
			return builder.AddNGameAudio();
		}
	}



	extension(IHost app)
	{
		public IHost UseWebAudio() => app.UseNGameAudio();
	}
}

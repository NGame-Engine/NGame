using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;

namespace NGame.Audio;



public static class AudioInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddNGameAudio()
		{
			builder.Services.AddSingleton<AudioSystem>();
			builder.Services.AddSingleton<IGlobalSoundPlayer>(services =>
				services.GetRequiredService<AudioSystem>()
			);

			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseNGameAudio() => app.UseUpdateable<AudioSystem>();
	}
}

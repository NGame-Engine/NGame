using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.Platform.Audio;



public static class AudioDecodingInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		/// <summary>
		/// Registers the managed Ogg Opus audio clip decoder.
		/// </summary>
		public IHostApplicationBuilder AddNGameAudioDecoding()
		{
			builder.Services.AddSingleton<IAudioClipDecoder, OggOpusAudioClipDecoder>();
			return builder;
		}
	}
}

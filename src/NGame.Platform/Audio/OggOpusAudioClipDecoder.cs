using NGame.Engine;
using NGame.Parallelism;

namespace NGame.Platform.Audio;



/// <summary>
/// Decodes Ogg Opus clips with the managed Concentus decoder on a background
/// thread, then resumes on the update loop.
/// </summary>
public sealed class OggOpusAudioClipDecoder(IAsyncScheduler asyncScheduler)
	: IAudioClipDecoder
{
	public ThreadAwaitable<DecodedAudioClip> DecodeAsync(
		ReadOnlyMemory<byte> data,
		CancellationToken cancellationToken = default
	) =>
		asyncScheduler.RunOnThread(
			ct => OggOpusDecoder.Decode(data, ct),
			cancellationToken
		);
}

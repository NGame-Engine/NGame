using NGame.Parallelism;

namespace NGame.Platform.Audio;



/// <summary>
/// Decodes audio asset data into PCM that platform audio backends can play.
/// </summary>
public interface IAudioClipDecoder
{
	/// <summary>
	/// Decodes an audio clip in the background and resumes on the update loop.
	/// </summary>
	/// <param name="data">Encoded audio asset data.</param>
	/// <param name="cancellationToken">Cancels the background decode.</param>
	/// <returns>Awaitable decoded clip.</returns>
	ThreadAwaitable<DecodedAudioClip> DecodeAsync(
		ReadOnlyMemory<byte> data,
		CancellationToken cancellationToken = default
	);
}

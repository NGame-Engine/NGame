namespace NGame.Platform.Audio;



/// <summary>
/// Decoded audio data ready to be uploaded to a platform audio backend.
/// Samples are interleaved 16-bit signed PCM at 48 kHz.
/// </summary>
/// <param name="Samples">Interleaved PCM samples.</param>
/// <param name="Channels">Number of audio channels.</param>
/// <param name="SampleRate">Sample rate in Hz.</param>
public sealed record DecodedAudioClip(
	short[] Samples,
	int Channels,
	int SampleRate
);

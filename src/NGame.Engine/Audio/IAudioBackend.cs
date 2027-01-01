using System.Numerics;

namespace NGame.Audio;



/// <summary>
/// Platform audio output used by the engine's audio system. The engine drives
/// playback through this interface, while the backend mixes on its own clock and
/// handles looping without needing frame updates.
/// </summary>
public interface IAudioBackend : IDisposable
{
	/// <summary>
	/// Decodes one clip's data and makes it available for playback. The data is
	/// in the engine's canonical audio asset format.
	/// </summary>
	ValueTask<uint> CreateClipAsync(
		ReadOnlyMemory<byte> data,
		CancellationToken cancellationToken = default
	);


	void DeleteClip(uint clipHandle);

	/// <summary>
	/// Creates a stopped voice for a clip. A positional voice is positioned in
	/// world space, a non-positional voice plays centered on the listener.
	/// </summary>
	uint CreateVoice(
		uint clipHandle,
		bool loop,
		bool positional,
		float volume
	);


	void DeleteVoice(uint voiceHandle);
	void PlayVoice(uint voiceHandle);
	void StopVoice(uint voiceHandle);
	bool IsVoicePlaying(uint voiceHandle);
	void SetVoiceLooping(uint voiceHandle, bool loop);
	void SetVoiceVolume(uint voiceHandle, float volume);
	void SetVoicePositional(uint voiceHandle, bool positional);
	void SetVoicePosition(uint voiceHandle, Vector3 position);


	/// <summary>
	/// Sets the listener pose. The engine uses Y up with +Z forward.
	/// </summary>
	void SetListener(Vector3 position, Vector3 forward, Vector3 up);
}

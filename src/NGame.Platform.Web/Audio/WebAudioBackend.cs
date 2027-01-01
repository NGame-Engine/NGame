using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Audio;
using NGame.Platform.Audio;

namespace NGame.Platform.Web.Audio;



internal sealed class WebAudioBackend(IAudioClipDecoder clipDecoder) : IAudioBackend
{
	public async ValueTask<uint> CreateClipAsync(
		ReadOnlyMemory<byte> data,
		CancellationToken cancellationToken = default
	)
	{
		var decoded = await clipDecoder.DecodeAsync(data, cancellationToken);
		var pcmBytes = MemoryMarshal
			.AsBytes(decoded.Samples.AsSpan())
			.ToArray();
		var clipId = WebAudioInterop.CreateClip(
			Convert.ToBase64String(pcmBytes),
			decoded.Channels,
			decoded.SampleRate
		);
		if (clipId <= 0)
		{
			throw new InvalidOperationException("Could not create a Web Audio clip.");
		}

		return (uint)clipId;
	}


	public void DeleteClip(uint clipHandle) =>
		WebAudioInterop.DeleteClip(ToId(clipHandle));


	public uint CreateVoice(
		uint clipHandle,
		bool loop,
		bool positional,
		float volume
	)
	{
		var voiceId = WebAudioInterop.CreateVoice(
			ToId(clipHandle),
			loop,
			positional,
			volume
		);
		if (voiceId <= 0)
		{
			throw new InvalidOperationException("Could not create a Web Audio voice.");
		}

		return (uint)voiceId;
	}


	public void DeleteVoice(uint voiceHandle) =>
		WebAudioInterop.DeleteVoice(ToId(voiceHandle));


	public void PlayVoice(uint voiceHandle) =>
		WebAudioInterop.PlayVoice(ToId(voiceHandle));


	public void StopVoice(uint voiceHandle) =>
		WebAudioInterop.StopVoice(ToId(voiceHandle));


	public bool IsVoicePlaying(uint voiceHandle) =>
		WebAudioInterop.IsVoicePlaying(ToId(voiceHandle));


	public void SetVoiceLooping(uint voiceHandle, bool loop) =>
		WebAudioInterop.SetVoiceLooping(ToId(voiceHandle), loop);


	public void SetVoiceVolume(uint voiceHandle, float volume) =>
		WebAudioInterop.SetVoiceVolume(ToId(voiceHandle), volume);


	public void SetVoicePositional(uint voiceHandle, bool positional) =>
		WebAudioInterop.SetVoicePositional(ToId(voiceHandle), positional);


	public void SetVoicePosition(uint voiceHandle, Vector3 position)
	{
		var webPosition = ToWebAudio(position);
		WebAudioInterop.SetVoicePosition(
			ToId(voiceHandle),
			webPosition.X,
			webPosition.Y,
			webPosition.Z
		);
	}


	public void SetListener(Vector3 position, Vector3 forward, Vector3 up)
	{
		var webPosition = ToWebAudio(position);
		var webForward = ToWebAudio(forward);
		var webUp = ToWebAudio(up);

		WebAudioInterop.SetListener(
			webPosition.X,
			webPosition.Y,
			webPosition.Z,
			webForward.X,
			webForward.Y,
			webForward.Z,
			webUp.X,
			webUp.Y,
			webUp.Z
		);
	}


	public void Dispose() => WebAudioInterop.Dispose();


	private static Vector3 ToWebAudio(Vector3 value) =>
		new(value.X, value.Y, -value.Z);


	private static int ToId(uint handle) => checked((int)handle);
}

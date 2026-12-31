using System.Numerics;
using NGame.Audio;
using Silk.NET.OpenAL;

namespace NGame.Platform.Desktop.Audio;



internal sealed unsafe class OpenAlAudioBackend : IAudioBackend
{
	private readonly AL _al;
	private readonly ALContext _alContext;
	private Device* _device;
	private Context* _context;
	private bool _disposed;


	public OpenAlAudioBackend()
	{
		_alContext = ALContext.GetApi(true);
		_al = AL.GetApi(true);

		try
		{
			_device = _alContext.OpenDevice("");
			if (_device == null)
			{
				throw new InvalidOperationException(
					"Could not open an OpenAL audio device."
				);
			}

			_context = _alContext.CreateContext(_device, null);
			if (_context == null)
			{
				throw new InvalidOperationException(
					"Could not create an OpenAL audio context."
				);
			}

			if (!_alContext.MakeContextCurrent(_context))
			{
				throw new InvalidOperationException(
					"Could not make the OpenAL audio context current."
				);
			}
		}
		catch
		{
			Dispose();
			throw;
		}

		_al.DistanceModel(DistanceModel.InverseDistanceClamped);
		SetListener(Vector3.Zero, Vector3.UnitZ, Vector3.UnitY);
	}


	public uint CreateClip(byte[] data)
	{
		var pcm = WavDecoder.Decode(data);
		var format = (pcm.Channels, pcm.BitsPerSample) switch
		{
			(1, 8) => BufferFormat.Mono8,
			(1, 16) => BufferFormat.Mono16,
			(2, 8) => BufferFormat.Stereo8,
			(2, 16) => BufferFormat.Stereo16,
			_ => throw new NotSupportedException("Unsupported WAV sample format."),
		};

		var buffer = _al.GenBuffer();
		try
		{
			fixed (byte* samples = pcm.Samples)
			{
				_al.BufferData(
					buffer,
					format,
					samples,
					pcm.Samples.Length,
					pcm.SampleRate
				);
			}
		}
		catch
		{
			_al.DeleteBuffer(buffer);
			throw;
		}

		return buffer;
	}


	public void DeleteClip(uint clipHandle) => _al.DeleteBuffer(clipHandle);


	public uint CreateVoice(
		uint clipHandle,
		bool loop,
		bool positional,
		float volume
	)
	{
		var voice = _al.GenSource();
		_al.SetSourceProperty(voice, SourceInteger.Buffer, clipHandle);
		_al.SetSourceProperty(voice, SourceBoolean.Looping, loop);
		_al.SetSourceProperty(voice, SourceFloat.Gain, volume);
		SetVoicePositional(voice, positional);

		return voice;
	}


	public void DeleteVoice(uint voiceHandle)
	{
		_al.SourceStop(voiceHandle);
		_al.DeleteSource(voiceHandle);
	}


	public void PlayVoice(uint voiceHandle) => _al.SourcePlay(voiceHandle);


	public void StopVoice(uint voiceHandle) => _al.SourceStop(voiceHandle);


	public bool IsVoicePlaying(uint voiceHandle)
	{
		_al.GetSourceProperty(
			voiceHandle,
			GetSourceInteger.SourceState,
			out int state
		);
		return (SourceState)state == SourceState.Playing;
	}


	public void SetVoiceLooping(uint voiceHandle, bool loop) =>
		_al.SetSourceProperty(voiceHandle, SourceBoolean.Looping, loop);


	public void SetVoiceVolume(uint voiceHandle, float volume) =>
		_al.SetSourceProperty(voiceHandle, SourceFloat.Gain, volume);


	public void SetVoicePositional(uint voiceHandle, bool positional)
	{
		_al.SetSourceProperty(
			voiceHandle,
			SourceBoolean.SourceRelative,
			!positional
		);

		if (!positional)
		{
			_al.SetSourceProperty(
				voiceHandle,
				SourceVector3.Position,
				0f,
				0f,
				0f
			);
		}
	}


	public void SetVoicePosition(uint voiceHandle, Vector3 position)
	{
		var openAlPosition = ToOpenAl(position);
		_al.SetSourceProperty(
			voiceHandle,
			SourceVector3.Position,
			openAlPosition.X,
			openAlPosition.Y,
			openAlPosition.Z
		);
	}


	public void SetListener(Vector3 position, Vector3 forward, Vector3 up)
	{
		var openAlPosition = ToOpenAl(position);
		var openAlForward = ToOpenAl(forward);
		var openAlUp = ToOpenAl(up);

		_al.SetListenerProperty(
			ListenerVector3.Position,
			openAlPosition.X,
			openAlPosition.Y,
			openAlPosition.Z
		);

		var orientation = stackalloc float[6]
		{
			openAlForward.X,
			openAlForward.Y,
			openAlForward.Z,
			openAlUp.X,
			openAlUp.Y,
			openAlUp.Z,
		};
		_al.SetListenerProperty(ListenerFloatArray.Orientation, orientation);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		if (_context != null)
		{
			_alContext.MakeContextCurrent(null);
			_alContext.DestroyContext(_context);
			_context = null;
		}

		if (_device != null)
		{
			_alContext.CloseDevice(_device);
			_device = null;
		}

		_al.Dispose();
		_alContext.Dispose();
	}


	private static Vector3 ToOpenAl(Vector3 value) =>
		new(value.X, value.Y, -value.Z);
}

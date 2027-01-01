using System.Numerics;
using NGame.Platform.Audio;

namespace NGame.Platform.Android.Audio;



internal sealed class SoftwareAudioMixer
{
	public const int SampleRate = 48000;
	public const int Channels = 2;
	private const float InverseDistanceReferenceDistance = 1f;
	private const float InverseDistanceMaxDistance = 10000f;

	private readonly Lock _gate = new();
	private readonly Dictionary<uint, VoiceState> _voices = [];
	private float[] _left = new float[1024];
	private float[] _right = new float[1024];
	private Vector3 _listenerPosition = Vector3.Zero;
	private Vector3 _listenerRight = Vector3.UnitX;
	private float _masterGain = 1f;


	public void SetListener(Vector3 position, Vector3 forward, Vector3 up)
	{
		var right = Vector3.Cross(up, forward);
		var lengthSquared = right.LengthSquared();
		var normalizedRight = lengthSquared > 0f
			? right / MathF.Sqrt(lengthSquared)
			: Vector3.UnitX;

		lock (_gate)
		{
			_listenerPosition = position;
			_listenerRight = normalizedRight;
		}
	}


	public void SetMasterGain(float gain)
	{
		lock (_gate)
		{
			_masterGain = Math.Max(0f, gain);
		}
	}


	public void CreateVoice(
		uint voiceHandle,
		DecodedAudioClip clip,
		bool loop,
		bool positional,
		float volume
	)
	{
		lock (_gate)
		{
			_voices[voiceHandle] = new VoiceState(clip, loop, positional, volume);
		}
	}


	public void DeleteVoice(uint voiceHandle)
	{
		lock (_gate)
		{
			_voices.Remove(voiceHandle);
		}
	}


	public void PlayVoice(uint voiceHandle)
	{
		lock (_gate)
		{
			if (!_voices.TryGetValue(voiceHandle, out var voice)) return;
			if (voice.FrameCount == 0) return;

			if (voice.CursorFrame >= voice.FrameCount)
			{
				voice.CursorFrame = 0;
			}

			voice.Playing = true;
		}
	}


	public void StopVoice(uint voiceHandle)
	{
		lock (_gate)
		{
			if (!_voices.TryGetValue(voiceHandle, out var voice)) return;

			voice.Playing = false;
			voice.CursorFrame = 0;
		}
	}


	public bool IsVoicePlaying(uint voiceHandle)
	{
		lock (_gate)
		{
			return _voices.TryGetValue(voiceHandle, out var voice) &&
				voice.Playing;
		}
	}


	public void SetVoiceLooping(uint voiceHandle, bool loop)
	{
		lock (_gate)
		{
			if (_voices.TryGetValue(voiceHandle, out var voice))
			{
				voice.Loop = loop;
			}
		}
	}


	public void SetVoiceVolume(uint voiceHandle, float volume)
	{
		lock (_gate)
		{
			if (_voices.TryGetValue(voiceHandle, out var voice))
			{
				voice.Volume = volume;
			}
		}
	}


	public void SetVoicePositional(uint voiceHandle, bool positional)
	{
		lock (_gate)
		{
			if (_voices.TryGetValue(voiceHandle, out var voice))
			{
				voice.Positional = positional;
			}
		}
	}


	public void SetVoicePosition(uint voiceHandle, Vector3 position)
	{
		lock (_gate)
		{
			if (_voices.TryGetValue(voiceHandle, out var voice))
			{
				voice.Position = position;
			}
		}
	}


	public void Clear()
	{
		lock (_gate)
		{
			_voices.Clear();
		}
	}


	public void Fill(Span<short> destination, int frameCount)
	{
		if (frameCount < 0 || destination.Length < frameCount * Channels)
		{
			throw new ArgumentException(
				"Destination is too small for the requested frame count.",
				nameof(destination)
			);
		}

		lock (_gate)
		{
			if (_left.Length < frameCount)
			{
				_left = new float[frameCount];
				_right = new float[frameCount];
			}

			var left = _left.AsSpan(0, frameCount);
			var right = _right.AsSpan(0, frameCount);
			left.Clear();
			right.Clear();

			foreach (var voice in _voices.Values)
			{
				if (!voice.Playing) continue;

				MixInto(voice, left, right);
			}

			for (var i = 0; i < frameCount; i++)
			{
				destination[i * Channels] = ToPcm16(left[i]);
				destination[i * Channels + 1] = ToPcm16(right[i]);
			}
		}
	}


	private void MixInto(
		VoiceState voice,
		Span<float> left,
		Span<float> right
	)
	{
		var samples = voice.Samples;
		var channels = voice.ClipChannels;
		var frameCount = voice.FrameCount;
		var volume = voice.Volume * _masterGain;

		var leftGain = 1f;
		var rightGain = 1f;

		if (voice.Positional)
		{
			var toSource = voice.Position - _listenerPosition;
			var distance = toSource.Length();
			var attenuation = InverseDistanceAttenuation(distance);
			var pan = 0f;

			if (distance > 0.0001f)
			{
				var direction = toSource / distance;
				pan = Math.Clamp(
					Vector3.Dot(direction, _listenerRight),
					-1f,
					1f
				);
			}

			var angle = (pan + 1f) * MathF.PI * 0.25f;
			leftGain = MathF.Cos(angle) * attenuation;
			rightGain = MathF.Sin(angle) * attenuation;
		}

		for (var i = 0; i < left.Length; i++)
		{
			if (!voice.Playing) break;

			var sampleIndex = voice.CursorFrame * channels;

			if (voice.Positional)
			{
				var mono = channels == 2
					? (samples[sampleIndex] + samples[sampleIndex + 1]) * (0.5f / 32768f)
					: samples[sampleIndex] / 32768f;

				left[i] += mono * leftGain * volume;
				right[i] += mono * rightGain * volume;
			}
			else if (channels == 2)
			{
				left[i] += samples[sampleIndex] / 32768f * volume;
				right[i] += samples[sampleIndex + 1] / 32768f * volume;
			}
			else
			{
				var mono = samples[sampleIndex] / 32768f * volume;
				left[i] += mono;
				right[i] += mono;
			}

			voice.CursorFrame++;
			if (voice.CursorFrame < frameCount) continue;

			if (voice.Loop)
			{
				voice.CursorFrame = 0;
			}
			else
			{
				voice.CursorFrame = frameCount;
				voice.Playing = false;
				break;
			}
		}
	}


	private static float InverseDistanceAttenuation(float distance)
	{
		var clamped = Math.Clamp(
			distance,
			InverseDistanceReferenceDistance,
			InverseDistanceMaxDistance
		);

		return InverseDistanceReferenceDistance /
			(InverseDistanceReferenceDistance + (clamped - InverseDistanceReferenceDistance));
	}


	private static short ToPcm16(float value)
	{
		var scaled = (int)MathF.Round(value * 32767f);
		return (short)Math.Clamp(scaled, short.MinValue, short.MaxValue);
	}



	private sealed class VoiceState
	{
		public VoiceState(
			DecodedAudioClip clip,
			bool loop,
			bool positional,
			float volume
		)
		{
			Samples = clip.Samples;
			ClipChannels = clip.Channels;
			FrameCount = clip.Channels > 0
				? clip.Samples.Length / clip.Channels
				: 0;
			Loop = loop;
			Positional = positional;
			Volume = volume;
		}


		public short[] Samples { get; }
		public int ClipChannels { get; }
		public int FrameCount { get; }
		public int CursorFrame { get; set; }
		public bool Loop { get; set; }
		public bool Positional { get; set; }
		public float Volume { get; set; }
		public Vector3 Position { get; set; }
		public bool Playing { get; set; }
	}
}

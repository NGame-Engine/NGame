using System.Numerics;
using Android.App;
using Android.Content;
using Android.Media;
using NGame.Audio;
using NGame.Platform.Audio;

namespace NGame.Platform.Android.Audio;



internal sealed class AndroidAudioBackend : IAudioBackend
{
	private const int BlockFrames = 1024;

	private readonly IAudioClipDecoder _clipDecoder;
	private readonly SoftwareAudioMixer _mixer = new();
	private readonly Dictionary<uint, DecodedAudioClip> _clips = [];
	private readonly AudioTrack _track;
	private readonly AudioManager? _audioManager;
	private readonly FocusChangeListener _focusListener;
	private readonly Thread _audioThread;
	private readonly short[] _outputBuffer =
		new short[BlockFrames * SoftwareAudioMixer.Channels];
	private readonly ManualResetEventSlim _resumeEvent = new(false);
	private readonly Lock _lifecycleGate = new();
	private AudioFocusRequestClass? _focusRequest;
	private uint _nextClipHandle = 1;
	private uint _nextVoiceHandle = 1;
	private volatile bool _running = true;
	private volatile bool _paused;
	private bool _activityPaused;
	private bool _hasAudioFocus = true;
	private bool _disposed;


	public AndroidAudioBackend(IAudioClipDecoder clipDecoder)
	{
		_clipDecoder = clipDecoder;
		_focusListener = new FocusChangeListener(OnFocusChanged);

		var context = Application.Context;
		_audioManager = context.GetSystemService(Context.AudioService) as AudioManager;
		_track = CreateAudioTrack();

		if (_track.State != AudioTrackState.Initialized)
		{
			_track.Release();
			_focusListener.Dispose();
			_resumeEvent.Dispose();
			throw new InvalidOperationException(
				"Could not initialize Android AudioTrack."
			);
		}

		RequestAudioFocus();
		_track.Play();

		_audioThread = new Thread(AudioThreadLoop)
		{
			IsBackground = true,
			Name = "NGame Android Audio",
		};
		_audioThread.Start();
	}


	public async ValueTask<uint> CreateClipAsync(
		ReadOnlyMemory<byte> data,
		CancellationToken cancellationToken = default
	)
	{
		var decoded = await _clipDecoder.DecodeAsync(data, cancellationToken);

		if (decoded.SampleRate != SoftwareAudioMixer.SampleRate)
		{
			throw new NotSupportedException(
				$"Android audio requires {SoftwareAudioMixer.SampleRate} Hz clips, found {decoded.SampleRate} Hz."
			);
		}

		if (decoded.Channels is not (1 or 2))
		{
			throw new NotSupportedException(
				$"Android audio supports mono and stereo clips, found {decoded.Channels} channels."
			);
		}

		var clipHandle = _nextClipHandle++;
		_clips.Add(clipHandle, decoded);
		return clipHandle;
	}


	public void DeleteClip(uint clipHandle)
	{
		_clips.Remove(clipHandle);
	}


	public uint CreateVoice(
		uint clipHandle,
		bool loop,
		bool positional,
		float volume
	)
	{
		if (!_clips.TryGetValue(clipHandle, out var clip))
		{
			throw new InvalidOperationException(
				$"Audio clip {clipHandle} does not exist."
			);
		}

		var voiceHandle = _nextVoiceHandle++;
		_mixer.CreateVoice(voiceHandle, clip, loop, positional, volume);
		return voiceHandle;
	}


	public void DeleteVoice(uint voiceHandle) => _mixer.DeleteVoice(voiceHandle);


	public void PlayVoice(uint voiceHandle) => _mixer.PlayVoice(voiceHandle);


	public void StopVoice(uint voiceHandle) => _mixer.StopVoice(voiceHandle);


	public bool IsVoicePlaying(uint voiceHandle) =>
		_mixer.IsVoicePlaying(voiceHandle);


	public void SetVoiceLooping(uint voiceHandle, bool loop) =>
		_mixer.SetVoiceLooping(voiceHandle, loop);


	public void SetVoiceVolume(uint voiceHandle, float volume) =>
		_mixer.SetVoiceVolume(voiceHandle, volume);


	public void SetVoicePositional(uint voiceHandle, bool positional) =>
		_mixer.SetVoicePositional(voiceHandle, positional);


	public void SetVoicePosition(uint voiceHandle, Vector3 position) =>
		_mixer.SetVoicePosition(voiceHandle, position);


	public void SetListener(Vector3 position, Vector3 forward, Vector3 up) =>
		_mixer.SetListener(position, forward, up);


	public void PauseFromActivity()
	{
		lock (_lifecycleGate)
		{
			if (_disposed) return;
			_activityPaused = true;
			UpdatePlaybackState();
		}
	}


	public void ResumeFromActivity()
	{
		lock (_lifecycleGate)
		{
			if (_disposed) return;
			_activityPaused = false;
			RequestAudioFocus();
			UpdatePlaybackState();
		}
	}


	public void Dispose()
	{
		lock (_lifecycleGate)
		{
			if (_disposed) return;
			_disposed = true;
			_running = false;
			_activityPaused = true;
			_resumeEvent.Set();
			AbandonAudioFocus();
		}

		try
		{
			_track.Pause();
			_track.Stop();
		}
		catch
		{
		}

		_audioThread.Join(500);

		try
		{
			_track.Flush();
			_track.Release();
		}
		catch
		{
		}

		_focusListener.Dispose();
		_resumeEvent.Dispose();
		_clips.Clear();
		_mixer.Clear();
	}


	private void AudioThreadLoop()
	{
		try
		{
			while (_running)
			{
				if (_paused)
				{
					_resumeEvent.Wait(50);
					continue;
				}

				_mixer.Fill(_outputBuffer, BlockFrames);

				if (!_running) break;
				if (_paused) continue;

				if (OperatingSystem.IsAndroidVersionAtLeast(23))
				{
					_track.Write(
						_outputBuffer,
						0,
						_outputBuffer.Length,
						WriteMode.Blocking
					);
				}
				else
				{
					_track.Write(_outputBuffer, 0, _outputBuffer.Length);
				}
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (Exception)
		{
		}
	}


	private void OnFocusChanged(AudioFocus focusChange)
	{
		lock (_lifecycleGate)
		{
			if (_disposed) return;

			switch (focusChange)
			{
				case AudioFocus.Gain:
				case AudioFocus.GainTransient:
				case AudioFocus.GainTransientExclusive:
				case AudioFocus.GainTransientMayDuck:
					_hasAudioFocus = true;
					_mixer.SetMasterGain(1f);
					break;
				case AudioFocus.Loss:
				case AudioFocus.LossTransient:
					_hasAudioFocus = false;
					break;
				case AudioFocus.LossTransientCanDuck:
					_hasAudioFocus = true;
					_mixer.SetMasterGain(0.3f);
					break;
				default:
					return;
			}

			UpdatePlaybackState();
		}
	}


	private void UpdatePlaybackState()
	{
		var shouldPlay = !_activityPaused && _hasAudioFocus;

		if (shouldPlay == !_paused) return;

		_paused = !shouldPlay;

		if (shouldPlay)
		{
			_resumeEvent.Set();
			try
			{
				_track.Play();
			}
			catch
			{
			}
		}
		else
		{
			_resumeEvent.Reset();
			try
			{
				_track.Pause();
			}
			catch
			{
			}
		}
	}


	private void RequestAudioFocus()
	{
		if (_audioManager == null) return;

		if (OperatingSystem.IsAndroidVersionAtLeast(26))
		{
			if (_focusRequest == null)
			{
				var builder = new AudioFocusRequestClass.Builder(AudioFocus.Gain);
				builder.SetAudioAttributes(CreateAudioAttributes());
				builder.SetOnAudioFocusChangeListener(_focusListener);
				builder.SetWillPauseWhenDucked(true);
				_focusRequest = builder.Build()!;
			}

			_audioManager.RequestAudioFocus(_focusRequest);
		}
		else
		{
			_audioManager.RequestAudioFocus(
				_focusListener,
				global::Android.Media.Stream.Music,
				AudioFocus.Gain
			);
		}
	}


	private void AbandonAudioFocus()
	{
		if (_audioManager == null) return;

		if (OperatingSystem.IsAndroidVersionAtLeast(26))
		{
			if (_focusRequest != null)
			{
				_audioManager.AbandonAudioFocusRequest(_focusRequest);
			}
		}
		else
		{
			_audioManager.AbandonAudioFocus(_focusListener);
		}
	}


	private static AudioTrack CreateAudioTrack()
	{
		var minBufferSize = AudioTrack.GetMinBufferSize(
			SoftwareAudioMixer.SampleRate,
			ChannelOut.Stereo,
			Encoding.Pcm16bit
		);
		var bufferSize = Math.Max(
			minBufferSize,
			BlockFrames * SoftwareAudioMixer.Channels * sizeof(short) * 2
		);

		if (OperatingSystem.IsAndroidVersionAtLeast(23))
		{
			var formatBuilder = new AudioFormat.Builder();
			formatBuilder.SetEncoding(Encoding.Pcm16bit);
			formatBuilder.SetSampleRate(SoftwareAudioMixer.SampleRate);
			formatBuilder.SetChannelMask(ChannelOut.Stereo);
			var format = formatBuilder.Build()!;

			var builder = new AudioTrack.Builder();
			builder.SetAudioAttributes(CreateAudioAttributes());
			builder.SetAudioFormat(format);
			builder.SetBufferSizeInBytes(bufferSize);
			builder.SetTransferMode(AudioTrackMode.Stream);

			if (OperatingSystem.IsAndroidVersionAtLeast(26))
			{
				builder.SetPerformanceMode(AudioTrackPerformanceMode.LowLatency);
			}

			return builder.Build()!;
		}

		return new AudioTrack(
			global::Android.Media.Stream.Music,
			SoftwareAudioMixer.SampleRate,
			ChannelOut.Stereo,
			Encoding.Pcm16bit,
			bufferSize,
			AudioTrackMode.Stream
		);
	}


	private static AudioAttributes CreateAudioAttributes()
	{
		var builder = new AudioAttributes.Builder();
		builder.SetUsage(AudioUsageKind.Game);
		builder.SetContentType(AudioContentType.Sonification);
		return builder.Build()!;
	}



	private sealed class FocusChangeListener : Java.Lang.Object,
		AudioManager.IOnAudioFocusChangeListener
	{
		private readonly Action<AudioFocus> _onChanged;


		public FocusChangeListener(Action<AudioFocus> onChanged)
		{
			_onChanged = onChanged;
		}


		public void OnAudioFocusChange(AudioFocus focusChange) =>
			_onChanged(focusChange);
	}
}

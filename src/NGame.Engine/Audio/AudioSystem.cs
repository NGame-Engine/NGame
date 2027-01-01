using System.Numerics;
using Microsoft.Extensions.Logging;
using NGame.Assets;
using NGame.Ecs;
using NGame.Engine;
using NGame.UpdateLoop;

namespace NGame.Audio;



/// <summary>
/// Synchronizes <see cref="AudioSource" /> and <see cref="AudioListener" /> components
/// with an <see cref="IAudioBackend" />.
/// </summary>
public sealed class AudioSystem(
	IEcs ecs,
	IAssetProvider assetProvider,
	IAudioBackend backend,
	ILogger<AudioSystem> logger
) : IUpdateable, IGlobalSoundPlayer, IDisposable
{
	private readonly Dictionary<Guid, VoiceState> _voicesById = [];
	private readonly Dictionary<Guid, ClipState> _clipsById = [];
	private readonly List<OneShotVoice> _oneShots = [];
	private readonly List<PendingOneShot> _pendingOneShots = [];
	private readonly HashSet<Guid> _seenSources = [];
	private readonly List<Guid> _removedSourceIds = [];
	private bool _disposed;


	public int AudioSourceLimit { get; set; } = 16;


	public void Update()
	{
		UpdateListener();
		UpdateSources();
		UpdatePendingOneShots();
		CleanupOneShots();
	}


	public void Play(Guid entityId)
	{
		if (!_voicesById.TryGetValue(entityId, out var state) || !state.HasVoice)
		{
			if (
				!ecs.IsAlive(entityId) ||
				!ecs.HasComponent<AudioSource>(entityId)
			)
			{
				return;
			}

			var source = ecs.GetComponent<AudioSource>(entityId);
			ApplySource(entityId, source, false);
			if (!_voicesById.TryGetValue(entityId, out state)) return;
		}

		if (state.HasVoice)
		{
			backend.PlayVoice(state.VoiceHandle);
			return;
		}

		if (state.ClipId != null)
		{
			state.PendingPlay = true;
		}
	}


	public void Stop(Guid entityId)
	{
		if (!_voicesById.TryGetValue(entityId, out var state)) return;

		state.PendingPlay = false;

		if (state.HasVoice)
		{
			backend.StopVoice(state.VoiceHandle);
		}
	}


	public void Play(AudioClip audioClip)
	{
		ArgumentNullException.ThrowIfNull(audioClip);

		if (AudioSourceLimit <= 0) return;

		while (_oneShots.Count + _pendingOneShots.Count >= AudioSourceLimit)
		{
			if (_oneShots.Count > 0)
			{
				DestroyOneShot(0);
			}
			else
			{
				var pending = _pendingOneShots[0];
				_pendingOneShots.RemoveAt(0);
				ReleaseClip(pending.ClipId);
			}
		}

		var clip = AcquireClip(audioClip.Id);
		if (clip.IsLoaded)
		{
			StartOneShot(audioClip.Id, clip.Handle);
		}
		else if (!clip.HasFailed)
		{
			_pendingOneShots.Add(new PendingOneShot(audioClip.Id));
		}
		else
		{
			ReleaseClip(audioClip.Id);
		}
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		foreach (var state in _voicesById.Values)
		{
			if (state.HasVoice)
			{
				backend.StopVoice(state.VoiceHandle);
				backend.DeleteVoice(state.VoiceHandle);
			}
		}

		foreach (var oneShot in _oneShots)
		{
			backend.DeleteVoice(oneShot.VoiceHandle);
		}

		foreach (var clip in _clipsById.Values)
		{
			clip.Cancellation?.Cancel();
			clip.Cancellation?.Dispose();

			if (clip.IsLoaded)
			{
				backend.DeleteClip(clip.Handle);
			}
		}

		_voicesById.Clear();
		_oneShots.Clear();
		_pendingOneShots.Clear();
		_clipsById.Clear();
	}


	private void UpdateListener()
	{
		var query = new FindListener();
		ecs.Execute<FindListener, AudioListener>(ref query);

		var position = Vector3.Zero;
		var forward = Vector3.UnitZ;
		var up = Vector3.UnitY;

		if (
			query.EntityId is { } listenerId &&
			ecs.HasComponent<Transform>(listenerId)
		)
		{
			var world = ecs.GetComponent<Transform>(listenerId).WorldMatrix;
			position = world.Translation;
			forward = NormalizeOr(
				Vector3.TransformNormal(Vector3.UnitZ, world),
				Vector3.UnitZ
			);
			up = NormalizeOr(
				Vector3.TransformNormal(Vector3.UnitY, world),
				Vector3.UnitY
			);
		}

		backend.SetListener(position, forward, up);
	}


	private void UpdateSources()
	{
		_seenSources.Clear();
		var query = new CollectSources(this);
		ecs.Execute<CollectSources, AudioSource>(ref query);

		_removedSourceIds.Clear();
		foreach (var entityId in _voicesById.Keys)
		{
			if (!_seenSources.Contains(entityId))
			{
				_removedSourceIds.Add(entityId);
			}
		}

		foreach (var entityId in _removedSourceIds)
		{
			var state = _voicesById[entityId];
			DestroyVoice(state);
			_voicesById.Remove(entityId);
		}
	}


	private void ApplySource(Guid entityId, AudioSource source, bool playOnCreate)
	{
		_seenSources.Add(entityId);

		if (!_voicesById.TryGetValue(entityId, out var state))
		{
			state = new VoiceState();
			_voicesById.Add(entityId, state);
		}

		var clipId = source.AudioClip?.Id;
		if (state.ClipId != clipId)
		{
			DestroyVoice(state);
			state.ClipId = clipId;
			state.PendingPlay = false;
			state.Loop = source.Loop;
			state.Volume = source.Volume;
			state.PlayOnEnable = source.PlayOnEnable;

			if (clipId is not { } newClipId) return;

			var clip = AcquireClip(newClipId);
			if (playOnCreate && source.PlayOnEnable)
			{
				state.PendingPlay = true;
			}

			if (clip.IsLoaded)
			{
				CreateVoice(entityId, state, clip.Handle, state.PendingPlay);
				state.PendingPlay = false;
			}

			return;
		}

		if (clipId is not { } currentClipId) return;

		if (!state.HasVoice)
		{
			if (source.PlayOnEnable && !state.PlayOnEnable)
			{
				state.PendingPlay = true;
			}

			state.PlayOnEnable = source.PlayOnEnable;
			state.Loop = source.Loop;
			state.Volume = source.Volume;

			if (
				_clipsById.TryGetValue(currentClipId, out var clip) &&
				clip.IsLoaded
			)
			{
				CreateVoice(entityId, state, clip.Handle, state.PendingPlay);
				state.PendingPlay = false;
			}

			return;
		}

		if (source.Loop != state.Loop)
		{
			state.Loop = source.Loop;
			backend.SetVoiceLooping(state.VoiceHandle, source.Loop);
		}

		if (source.Volume != state.Volume)
		{
			state.Volume = source.Volume;
			backend.SetVoiceVolume(state.VoiceHandle, source.Volume);
		}

		var isPositional = HasTransform(entityId);
		if (isPositional != state.Positional)
		{
			state.Positional = isPositional;
			backend.SetVoicePositional(state.VoiceHandle, isPositional);
		}

		if (isPositional)
		{
			var position = GetWorldPosition(entityId);
			if (position != state.Position)
			{
				state.Position = position;
				backend.SetVoicePosition(state.VoiceHandle, position);
			}
		}

		if (source.PlayOnEnable && !state.PlayOnEnable)
		{
			backend.PlayVoice(state.VoiceHandle);
		}

		state.PlayOnEnable = source.PlayOnEnable;
	}


	private void CreateVoice(
		Guid entityId,
		VoiceState state,
		uint clipHandle,
		bool play
	)
	{
		var positional = HasTransform(entityId);
		var voiceHandle = backend.CreateVoice(
			clipHandle,
			state.Loop,
			positional,
			state.Volume
		);

		state.HasVoice = true;
		state.VoiceHandle = voiceHandle;
		state.Positional = positional;

		if (positional)
		{
			state.Position = GetWorldPosition(entityId);
			backend.SetVoicePosition(voiceHandle, state.Position);
		}

		if (play)
		{
			backend.PlayVoice(voiceHandle);
		}
	}


	private void UpdatePendingOneShots()
	{
		for (var i = _pendingOneShots.Count - 1; i >= 0; i--)
		{
			var pending = _pendingOneShots[i];
			if (!_clipsById.TryGetValue(pending.ClipId, out var clip))
			{
				_pendingOneShots.RemoveAt(i);
				continue;
			}

			if (clip.IsLoaded)
			{
				_pendingOneShots.RemoveAt(i);
				StartOneShot(pending.ClipId, clip.Handle);
			}
			else if (clip.HasFailed)
			{
				_pendingOneShots.RemoveAt(i);
				ReleaseClip(pending.ClipId);
			}
		}
	}


	private void StartOneShot(Guid clipId, uint clipHandle)
	{
		var voiceHandle = backend.CreateVoice(
			clipHandle,
			false,
			false,
			1f
		);
		backend.PlayVoice(voiceHandle);

		_oneShots.Add(new OneShotVoice(voiceHandle, clipId));
	}


	private void CleanupOneShots()
	{
		for (var i = _oneShots.Count - 1; i >= 0; i--)
		{
			if (backend.IsVoicePlaying(_oneShots[i].VoiceHandle)) continue;

			DestroyOneShot(i);
		}
	}


	private void DestroyOneShot(int index)
	{
		var oneShot = _oneShots[index];
		_oneShots.RemoveAt(index);
		backend.DeleteVoice(oneShot.VoiceHandle);
		ReleaseClip(oneShot.ClipId);
	}


	private void DestroyVoice(VoiceState state)
	{
		if (state.HasVoice)
		{
			state.HasVoice = false;
			backend.StopVoice(state.VoiceHandle);
			backend.DeleteVoice(state.VoiceHandle);
		}

		if (state.ClipId is { } clipId)
		{
			state.ClipId = null;
			ReleaseClip(clipId);
		}
	}


	private ClipState AcquireClip(Guid clipId)
	{
		if (_clipsById.TryGetValue(clipId, out var existingClip))
		{
			existingClip.ReferenceCount++;
			return existingClip;
		}

		var clip = new ClipState(clipId)
		{
			ReferenceCount = 1,
			Cancellation = new CancellationTokenSource(),
		};
		_clipsById.Add(clipId, clip);
		_ = LoadClipAsync(clip, clip.Cancellation.Token);
		return clip;
	}


	private async Task LoadClipAsync(
		ClipState clip,
		CancellationToken cancellationToken
	)
	{
		try
		{
			var data = await assetProvider.GetDataAsync(clip.Id, cancellationToken);
			var handle = await backend.CreateClipAsync(data, cancellationToken);

			if (
				_disposed ||
				cancellationToken.IsCancellationRequested ||
				!_clipsById.TryGetValue(clip.Id, out var currentClip) ||
				!ReferenceEquals(currentClip, clip)
			)
			{
				if (!_disposed)
				{
					backend.DeleteClip(handle);
				}

				return;
			}

			clip.Handle = handle;
			clip.IsLoaded = true;
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			clip.HasFailed = true;
			if (!_disposed)
			{
				logger.LogError(
					exception,
					"Failed to load audio clip {ClipId}",
					clip.Id
				);
			}
		}
	}


	private void ReleaseClip(Guid clipId)
	{
		if (!_clipsById.TryGetValue(clipId, out var clip)) return;

		clip.ReferenceCount--;
		if (clip.ReferenceCount > 0) return;

		_clipsById.Remove(clipId);
		clip.Cancellation?.Cancel();
		clip.Cancellation?.Dispose();

		if (clip.IsLoaded)
		{
			backend.DeleteClip(clip.Handle);
		}
	}


	private bool HasTransform(Guid entityId) =>
		ecs.HasComponent<Transform>(entityId);


	private Vector3 GetWorldPosition(Guid entityId) =>
		ecs.GetComponent<Transform>(entityId).WorldMatrix.Translation;


	private static Vector3 NormalizeOr(Vector3 value, Vector3 fallback)
	{
		var lengthSquared = value.LengthSquared();
		return lengthSquared > 0f ? value / MathF.Sqrt(lengthSquared) : fallback;
	}



	private sealed class VoiceState
	{
		public Guid? ClipId;
		public bool HasVoice;
		public uint VoiceHandle;
		public bool Loop;
		public float Volume = 1f;
		public bool Positional;
		public Vector3 Position;
		public bool PlayOnEnable;
		public bool PendingPlay;
	}



	private sealed class ClipState(Guid id)
	{
		public Guid Id { get; } = id;
		public int ReferenceCount { get; set; }
		public CancellationTokenSource? Cancellation { get; set; }
		public bool IsLoaded { get; set; }
		public bool HasFailed { get; set; }
		public uint Handle { get; set; }
	}



	private readonly record struct OneShotVoice(uint VoiceHandle, Guid ClipId);
	private readonly record struct PendingOneShot(Guid ClipId);



	private struct FindListener : IQuery<AudioListener>
	{
		public Guid? EntityId { get; private set; }


		public void Execute(
			Span<Guid> entityIds,
			Span<AudioListener> componentSpan
		)
		{
			if (entityIds.Length > 0) EntityId = entityIds[0];
		}
	}



	private readonly struct CollectSources(AudioSystem system)
		: IQuery<AudioSource>
	{
		public void Execute(
			Span<Guid> entityIds,
			Span<AudioSource> componentSpan
		)
		{
			for (var i = 0; i < entityIds.Length; i++)
			{
				system.ApplySource(entityIds[i], componentSpan[i], true);
			}
		}
	}
}

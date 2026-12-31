using System.Numerics;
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
	IAudioBackend backend
) : IUpdateable, IGlobalSoundPlayer, IDisposable
{
	private readonly Dictionary<Guid, VoiceState> _voicesById = [];
	private readonly Dictionary<Guid, ClipState> _clipsById = [];
	private readonly List<OneShotVoice> _oneShots = [];
	private readonly HashSet<Guid> _seenSources = [];
	private readonly List<Guid> _removedSourceIds = [];
	private bool _disposed;


	public int AudioSourceLimit { get; set; } = 16;


	public void Update()
	{
		UpdateListener();
		UpdateSources();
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
			if (
				!_voicesById.TryGetValue(entityId, out state) ||
				!state.HasVoice
			)
			{
				return;
			}
		}

		backend.PlayVoice(state.VoiceHandle);
	}


	public void Stop(Guid entityId)
	{
		if (!_voicesById.TryGetValue(entityId, out var state) || !state.HasVoice)
		{
			return;
		}

		backend.StopVoice(state.VoiceHandle);
	}


	public void Play(AudioClip audioClip)
	{
		ArgumentNullException.ThrowIfNull(audioClip);

		if (AudioSourceLimit <= 0) return;

		while (_oneShots.Count >= AudioSourceLimit)
		{
			DestroyOneShot(0);
		}

		var clip = AcquireClip(audioClip.Id);
		var voiceHandle = backend.CreateVoice(
			clip.Handle,
			false,
			false,
			1f
		);
		backend.PlayVoice(voiceHandle);

		_oneShots.Add(new OneShotVoice(voiceHandle, audioClip.Id));
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		foreach (var state in _voicesById.Values)
		{
			DestroyVoice(state);
		}

		_voicesById.Clear();

		foreach (var oneShot in _oneShots)
		{
			backend.DeleteVoice(oneShot.VoiceHandle);
			ReleaseClip(oneShot.ClipId);
		}

		_oneShots.Clear();

		foreach (var clip in _clipsById.Values.ToList())
		{
			backend.DeleteClip(clip.Handle);
		}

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

			if (clipId is { } newClipId)
			{
				var clip = AcquireClip(newClipId);
				var positional = HasTransform(entityId);
				var voiceHandle = backend.CreateVoice(
					clip.Handle,
					source.Loop,
					positional,
					source.Volume
				);

				state.ClipId = newClipId;
				state.HasVoice = true;
				state.VoiceHandle = voiceHandle;
				state.Loop = source.Loop;
				state.Volume = source.Volume;
				state.Positional = positional;
				state.PlayOnEnable = source.PlayOnEnable;

				if (positional)
				{
					state.Position = GetWorldPosition(entityId);
					backend.SetVoicePosition(voiceHandle, state.Position);
				}

				if (playOnCreate && source.PlayOnEnable)
				{
					backend.PlayVoice(voiceHandle);
				}

				return;
			}
		}

		if (!state.HasVoice) return;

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
		if (!state.HasVoice) return;

		state.HasVoice = false;
		var handle = state.VoiceHandle;
		backend.StopVoice(handle);
		backend.DeleteVoice(handle);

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

		var data = assetProvider.GetData(clipId);
		var clip = new ClipState(backend.CreateClip(data));
		_clipsById.Add(clipId, clip);
		return clip;
	}


	private void ReleaseClip(Guid clipId)
	{
		if (!_clipsById.TryGetValue(clipId, out var clip)) return;

		clip.ReferenceCount--;
		if (clip.ReferenceCount > 0) return;

		_clipsById.Remove(clipId);
		backend.DeleteClip(clip.Handle);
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
	}



	private sealed class ClipState(uint handle)
	{
		public uint Handle { get; } = handle;
		public int ReferenceCount { get; set; } = 1;
	}



	private readonly record struct OneShotVoice(uint VoiceHandle, Guid ClipId);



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

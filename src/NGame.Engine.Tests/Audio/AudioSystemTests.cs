using System.Numerics;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Audio;
using NGame.DefaultComponents;
using NGame.Ecs;
using NGame.Ecs.ChangeBuffers;
using NGame.Engine;
using NGame.UpdateLoop;
using NSubstitute;

namespace NGame.Engine.Tests.Audio;



public class AudioSystemTests
{
	private static readonly Guid ClipId = Guid.NewGuid();


	[Fact]
	public void Update_CreatesVoiceForAudioSource()
	{
		using var context = TestContext.Create();
		context.AddEntity(
			new AudioSource
			{
				AudioClip = new AudioClip { Id = ClipId },
				Volume = 0.5f,
				Loop = true,
				PlayOnEnable = true,
			}
		);

		context.Tick();

		context.Backend.CreatedClips.Should().ContainSingle()
			.Which.Should().Equal(TestContext.ClipData);
		context.Backend.Voices.Should().ContainSingle();
		var voice = context.Backend.Voices[0];
		voice.Positional.Should().BeFalse();
		voice.Loop.Should().BeTrue();
		voice.Volume.Should().Be(0.5f);
		context.Backend.PlayedVoices.Should().Equal(voice.Handle);
	}


	[Fact]
	public void Update_PlaysPositionalAudioSourceAtTransform()
	{
		using var context = TestContext.Create();
		context.AddEntity(
			new Transform { Position = new Vector3(3, 4, 5) },
			new AudioSource
			{
				AudioClip = new AudioClip { Id = ClipId },
				PlayOnEnable = true,
			}
		);

		context.Tick();

		var voice = context.Backend.Voices.Should().ContainSingle().Subject;
		voice.Positional.Should().BeTrue();
		context.Backend.VoicePositions.Should().ContainKey(voice.Handle)
			.WhoseValue.Should().Be(new Vector3(3, 4, 5));
	}


	[Fact]
	public void Update_AppliesComponentChangesWithoutRecreatingVoice()
	{
		using var context = TestContext.Create();
		var entityId = context.AddEntity(
			new AudioSource
			{
				AudioClip = new AudioClip { Id = ClipId },
			}
		);
		context.Tick();
		var voice = context.Backend.Voices.Should().ContainSingle().Subject;
		context.Backend.PlayedVoices.Should().BeEmpty();

		context.UpdateComponent<AudioSource>(
			entityId,
			new AudioSource
			{
				AudioClip = new AudioClip { Id = ClipId },
				Loop = true,
				Volume = 0.25f,
				PlayOnEnable = true,
			}
		);
		context.Tick();

		context.Backend.Voices.Should().ContainSingle();
		voice.Loop.Should().BeTrue();
		voice.Volume.Should().Be(0.25f);
		context.Backend.PlayedVoices.Should().Equal(voice.Handle);
	}


	[Fact]
	public void Update_PlaysPendingSourceWhenClipFinishesLoading()
	{
		using var context = TestContext.Create();
		var loading = new TaskCompletionSource<byte[]>();
		context.AssetProvider
			.GetDataAsync(ClipId, Arg.Any<CancellationToken>())
			.Returns(loading.Task);
		context.AddEntity(
			new AudioSource
			{
				AudioClip = new AudioClip { Id = ClipId },
				PlayOnEnable = true,
			}
		);

		context.Tick();
		context.Backend.Voices.Should().BeEmpty();

		loading.SetResult(TestContext.ClipData);
		context.Pump();

		var voice = context.Backend.Voices.Should().ContainSingle().Subject;
		context.Backend.PlayedVoices.Should().Equal(voice.Handle);
	}


	[Fact]
	public void Update_ReleasesVoiceAndClipWhenEntityIsDestroyed()
	{
		using var context = TestContext.Create();
		var entityId = context.AddEntity(
			new AudioSource
			{
				AudioClip = new AudioClip { Id = ClipId },
				PlayOnEnable = true,
			}
		);
		context.Tick();
		var voice = context.Backend.Voices.Should().ContainSingle().Subject;

		context.Ecs.DestroyEntity(entityId);
		context.Tick();

		context.Backend.DeletedVoices.Should().Equal(voice.Handle);
		context.Backend.DeletedClips.Should().HaveCount(1);
	}


	[Fact]
	public void Update_PassesListenerPoseFromTransform()
	{
		using var context = TestContext.Create();
		context.AddEntity(
			new Transform { Position = new Vector3(1, 2, 3) },
			new AudioListener()
		);

		context.Tick();

		var listener = context.Backend.ListenerPose;
		listener.Position.Should().Be(new Vector3(1, 2, 3));
		listener.Forward.Should().Be(Vector3.UnitZ);
		listener.Up.Should().Be(Vector3.UnitY);
	}


	[Fact]
	public void PlayGlobal_CreatesOneShotVoice()
	{
		using var context = TestContext.Create();
		var player = context.App.Services.GetRequiredService<IGlobalSoundPlayer>();

		player.Play(new AudioClip { Id = ClipId });
		context.Backend.Voices.Should().ContainSingle();
		var voice = context.Backend.Voices[0];
		voice.Positional.Should().BeFalse();
		context.Backend.PlayedVoices.Should().Equal(voice.Handle);
	}



	private sealed class TestContext : IDisposable
	{
		public static readonly byte[] ClipData = [1, 2, 3];


		private readonly IHost _app;


		private TestContext(
			IHost app,
			FakeAudioBackend backend,
			IAssetProvider assetProvider
		)
		{
			_app = app;
			Backend = backend;
			AssetProvider = assetProvider;
		}


		public IHost App => _app;
		public FakeAudioBackend Backend { get; }
		public IAssetProvider AssetProvider { get; }
		public IEcs Ecs => _app.Services.GetRequiredService<IEcs>();


		public static TestContext Create()
		{
			var builder = Host.CreateApplicationBuilder();
			builder.AddNGame().AddNGameAudio();

			var assetProvider = Substitute.For<IAssetProvider>();
			assetProvider
				.GetDataAsync(ClipId, Arg.Any<CancellationToken>())
				.Returns(Task.FromResult(ClipData));

			var backend = new FakeAudioBackend();
			builder.Services.AddSingleton(assetProvider);
			builder.Services.AddSingleton<IAudioBackend>(backend);

			var app = builder.Build();
			app.UseNGame().UseNGameAudio();

			return new TestContext(app, backend, assetProvider);
		}


		public Guid AddEntity(params object[] components)
		{
			var entityId = Ecs.AddEntity("AudioEntity")
				.WithComponents(components)
				.EntityId;
			ApplyChanges();
			return entityId;
		}


		public void UpdateComponent<TComponent>(Guid entityId, TComponent component)
			where TComponent : notnull
		{
			Ecs.UpdateExistingComponent(entityId, component);
			ApplyChanges();
		}


		public void Tick()
		{
			ApplyChanges();
			App.Services.GetRequiredService<TransformSystem>().Update();
			App.Services.GetRequiredService<AudioSystem>().Update();
		}


		public void Pump() =>
			App.Services.GetRequiredService<IUpdateTimer>().RunUpdates();


		private void ApplyChanges() =>
			App.Services.GetRequiredService<FrameChangeApplier>().Update();


		public void Dispose() => _app.Dispose();
	}



	private sealed class FakeAudioBackend : IAudioBackend
	{
		private uint _nextClipHandle = 1;
		private uint _nextVoiceHandle = 1;

		public List<byte[]> CreatedClips { get; } = [];
		public List<uint> DeletedClips { get; } = [];
		public List<FakeVoice> Voices { get; } = [];
		public List<uint> PlayedVoices { get; } = [];
		public List<uint> DeletedVoices { get; } = [];
		public Dictionary<uint, Vector3> VoicePositions { get; } = [];
		public (Vector3 Position, Vector3 Forward, Vector3 Up) ListenerPose { get; private set; }


		public ValueTask<uint> CreateClipAsync(
			ReadOnlyMemory<byte> data,
			CancellationToken cancellationToken = default
		)
		{
			CreatedClips.Add(data.ToArray());
			return ValueTask.FromResult(_nextClipHandle++);
		}


		public void DeleteClip(uint clipHandle) => DeletedClips.Add(clipHandle);


		public uint CreateVoice(
			uint clipHandle,
			bool loop,
			bool positional,
			float volume
		)
		{
			var handle = _nextVoiceHandle++;
			Voices.Add(new FakeVoice(handle, clipHandle, loop, positional, volume));
			return handle;
		}


		public void DeleteVoice(uint voiceHandle) => DeletedVoices.Add(voiceHandle);
		public void PlayVoice(uint voiceHandle) => PlayedVoices.Add(voiceHandle);
		public void StopVoice(uint voiceHandle) { }


		public bool IsVoicePlaying(uint voiceHandle) => true;


		public void SetVoiceLooping(uint voiceHandle, bool loop) =>
			GetVoice(voiceHandle).Loop = loop;


		public void SetVoiceVolume(uint voiceHandle, float volume) =>
			GetVoice(voiceHandle).Volume = volume;


		public void SetVoicePositional(uint voiceHandle, bool positional) =>
			GetVoice(voiceHandle).Positional = positional;


		public void SetVoicePosition(uint voiceHandle, Vector3 position) =>
			VoicePositions[voiceHandle] = position;


		public void SetListener(Vector3 position, Vector3 forward, Vector3 up) =>
			ListenerPose = (position, forward, up);


		public void Dispose() { }


		private FakeVoice GetVoice(uint handle) =>
			Voices.Single(x => x.Handle == handle);
	}



	private sealed class FakeVoice(
		uint handle,
		uint clipHandle,
		bool loop,
		bool positional,
		float volume
	)
	{
		public uint Handle { get; } = handle;
		public uint ClipHandle { get; } = clipHandle;
		public bool Loop { get; set; } = loop;
		public bool Positional { get; set; } = positional;
		public float Volume { get; set; } = volume;
	}
}

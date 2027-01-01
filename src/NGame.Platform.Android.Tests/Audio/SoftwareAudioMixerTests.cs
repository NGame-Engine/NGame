using System.Numerics;
using AwesomeAssertions;
using NGame.Platform.Android.Audio;
using NGame.Platform.Audio;

namespace NGame.Platform.Android.Tests.Audio;



public class SoftwareAudioMixerTests
{
	private const int Frames = 4;


	[Fact]
	public void Fill_MixesMonoClipIntoBothChannels()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.CreateVoice(
			VoiceHandle,
			CreateMonoClip(10000, 4),
			loop: false,
			positional: false,
			volume: 1f
		);
		mixer.PlayVoice(VoiceHandle);

		var output = Render(mixer, 2);

		output[0].Should().Be(10000);
		output[1].Should().Be(10000);
		output[2].Should().Be(10000);
		output[3].Should().Be(10000);
		mixer.IsVoicePlaying(VoiceHandle).Should().BeTrue();
	}


	[Fact]
	public void Fill_PreservesStereoChannels()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.CreateVoice(
			VoiceHandle,
			new DecodedAudioClip([10000, -10000], 2, 48000),
			loop: false,
			positional: false,
			volume: 0.5f
		);
		mixer.PlayVoice(VoiceHandle);

		var output = Render(mixer, 1);

		output[0].Should().Be(5000);
		output[1].Should().Be(-5000);
	}


	[Fact]
	public void Fill_ClampsToPcmRange()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.CreateVoice(
			VoiceHandle,
			CreateMonoClip(20000, 1),
			loop: false,
			positional: false,
			volume: 2f
		);
		mixer.PlayVoice(VoiceHandle);

		var output = Render(mixer, 1);

		output[0].Should().Be(short.MaxValue);
		output[1].Should().Be(short.MaxValue);
	}


	[Fact]
	public void Fill_LoopsVoiceAndStopsNonLoopingVoice()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.CreateVoice(
			LoopingVoice,
			new DecodedAudioClip([1000, 2000], 1, 48000),
			loop: true,
			positional: false,
			volume: 1f
		);
		mixer.PlayVoice(LoopingVoice);

		var looped = Render(mixer, 4);

		looped[0].Should().Be(1000);
		looped[2].Should().Be(2000);
		looped[4].Should().Be(1000);
		looped[6].Should().Be(2000);
		mixer.IsVoicePlaying(LoopingVoice).Should().BeTrue();

		mixer.CreateVoice(
			OneShotVoice,
			new DecodedAudioClip([1000, 2000], 1, 48000),
			loop: false,
			positional: false,
			volume: 1f
		);
		mixer.PlayVoice(OneShotVoice);
		mixer.StopVoice(LoopingVoice);

		var oneShot = Render(mixer, 3);

		oneShot[0].Should().Be(1000);
		oneShot[2].Should().Be(2000);
		oneShot[4].Should().Be(0);
		mixer.IsVoicePlaying(OneShotVoice).Should().BeFalse();
	}


	[Fact]
	public void PlayVoice_RestartsFinishedVoice()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.CreateVoice(
			VoiceHandle,
			CreateMonoClip(1000, 1),
			loop: false,
			positional: false,
			volume: 1f
		);
		mixer.PlayVoice(VoiceHandle);
		Render(mixer, 1);
		mixer.IsVoicePlaying(VoiceHandle).Should().BeFalse();

		mixer.PlayVoice(VoiceHandle);
		var output = Render(mixer, 1);

		output[0].Should().Be(1000);
		mixer.IsVoicePlaying(VoiceHandle).Should().BeFalse();
	}


	[Fact]
	public void Fill_PansAndAttenuatesPositionalVoice()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.SetListener(Vector3.Zero, Vector3.UnitZ, Vector3.UnitY);
		mixer.CreateVoice(
			VoiceHandle,
			CreateMonoClip(10000, 1),
			loop: true,
			positional: true,
			volume: 1f
		);
		mixer.SetVoicePosition(VoiceHandle, new Vector3(2, 0, 0));
		mixer.PlayVoice(VoiceHandle);

		var right = Render(mixer, 1);

		right[0].Should().Be(0);
		right[1].Should().Be(5000);

		mixer.SetVoicePosition(VoiceHandle, new Vector3(-2, 0, 0));
		var left = Render(mixer, 1);

		left[0].Should().Be(5000);
		left[1].Should().Be(0);
	}


	[Fact]
	public void Fill_CentersPositionalVoiceAtEqualPower()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.SetListener(Vector3.Zero, Vector3.UnitZ, Vector3.UnitY);
		mixer.CreateVoice(
			VoiceHandle,
			CreateMonoClip(10000, 1),
			loop: true,
			positional: true,
			volume: 1f
		);
		mixer.SetVoicePosition(VoiceHandle, new Vector3(0, 0, 2));
		mixer.PlayVoice(VoiceHandle);

		var output = Render(mixer, 1);

		output[0].Should().Be(3535);
		output[1].Should().Be(3535);
	}


	[Fact]
	public void Fill_DeletesVoice()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.CreateVoice(
			VoiceHandle,
			CreateMonoClip(10000, 1),
			loop: true,
			positional: false,
			volume: 1f
		);
		mixer.PlayVoice(VoiceHandle);

		mixer.DeleteVoice(VoiceHandle);

		mixer.IsVoicePlaying(VoiceHandle).Should().BeFalse();
		Render(mixer, 1).Should().AllBeEquivalentTo((short)0);
	}


	[Fact]
	public void Fill_AppliesMasterGain()
	{
		var mixer = new SoftwareAudioMixer();
		mixer.CreateVoice(
			VoiceHandle,
			CreateMonoClip(10000, 1),
			loop: true,
			positional: false,
			volume: 1f
		);
		mixer.SetMasterGain(0.5f);
		mixer.PlayVoice(VoiceHandle);

		var output = Render(mixer, 1);

		output[0].Should().Be(5000);
		output[1].Should().Be(5000);
	}


	private const uint VoiceHandle = 1;
	private const uint LoopingVoice = 2;
	private const uint OneShotVoice = 3;


	private static DecodedAudioClip CreateMonoClip(short value, int frames)
	{
		var samples = new short[frames];
		Array.Fill(samples, value);
		return new DecodedAudioClip(samples, 1, 48000);
	}


	private static short[] Render(SoftwareAudioMixer mixer, int frames)
	{
		var output = new short[frames * SoftwareAudioMixer.Channels];
		mixer.Fill(output, frames);
		return output;
	}
}

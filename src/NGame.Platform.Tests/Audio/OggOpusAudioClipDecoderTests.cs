using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Platform.Audio;
using NGame.UpdateLoop;

namespace NGame.Platform.Tests.Audio;



public class OggOpusAudioClipDecoderTests
{
	[Fact]
	public async Task DecodeAsync_ResumesOnUpdateLoopWithDecodedClip()
	{
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame().AddNGameAudioDecoding();
		using var app = builder.Build();

		var previousContext = SynchronizationContext.Current;
		try
		{
			app.UseNGame();
		}
		finally
		{
			SynchronizationContext.SetSynchronizationContext(previousContext);
		}

		var decoder = app.Services.GetRequiredService<IAudioClipDecoder>();
		var updateTimer = app.Services.GetRequiredService<IUpdateTimer>();
		var data = OggOpusTestFile.Encode(channels: 1, frames: 4800);

		var task = DecodeAsync();
		while (!task.IsCompleted)
		{
			updateTimer.RunUpdates();
			await Task.Yield();
		}

		var clip = await task;

		clip.Channels.Should().Be(1);
		clip.SampleRate.Should().Be(48000);
		clip.Samples.Should().HaveCount(4800);
		return;

		async Task<DecodedAudioClip> DecodeAsync() => await decoder.DecodeAsync(data);
	}
}

using AwesomeAssertions;
using NGame.Platform.Audio;

namespace NGame.Platform.Tests.Audio;



public class OggOpusDecoderTests
{
	[Fact]
	public void Decode_ReadsMonoOggOpus()
	{
		var data = OggOpusTestFile.Encode(channels: 1, frames: 9600);

		var clip = OggOpusDecoder.Decode(data, CancellationToken.None);

		clip.Channels.Should().Be(1);
		clip.SampleRate.Should().Be(48000);
		clip.Samples.Should().HaveCount(9600);
		clip.Samples.Should().Contain(x => Math.Abs(x) > 1000);
	}


	[Fact]
	public void Decode_ReadsStereoOggOpus()
	{
		var data = OggOpusTestFile.Encode(channels: 2, frames: 4800);

		var clip = OggOpusDecoder.Decode(data, CancellationToken.None);

		clip.Channels.Should().Be(2);
		clip.SampleRate.Should().Be(48000);
		clip.Samples.Should().HaveCount(4800 * 2);
	}


	[Fact]
	public void Decode_TrimsPreSkipAndFinalGranule()
	{
		var data = OggOpusTestFile.Encode(
			channels: 1,
			frames: 9600,
			preSkip: 312,
			endTrimFrames: 500
		);

		var clip = OggOpusDecoder.Decode(data, CancellationToken.None);

		clip.Samples.Should().HaveCount(9600 - 500);
	}


	[Fact]
	public void Decode_RejectsNonOggData()
	{
		Action act = () =>
			OggOpusDecoder.Decode("not an ogg file"u8.ToArray(), CancellationToken.None);

		act.Should().Throw<InvalidDataException>();
	}


	[Fact]
	public void Decode_RejectsTruncatedPage()
	{
		var data = OggOpusTestFile.Encode();
		var truncated = data[..^5];

		Action act = () =>
			OggOpusDecoder.Decode(truncated, CancellationToken.None);

		act.Should().Throw<InvalidDataException>();
	}


	[Fact]
	public void Decode_RejectsUnsupportedChannelCount()
	{
		var data = OggOpusTestFile.BuildHeaderOnly(channels: 3, mappingFamily: 0);

		Action act = () =>
			OggOpusDecoder.Decode(data, CancellationToken.None);

		act.Should().Throw<NotSupportedException>();
	}


	[Fact]
	public void Decode_RejectsUnsupportedChannelMappingFamily()
	{
		var data = OggOpusTestFile.BuildHeaderOnly(channels: 2, mappingFamily: 1);

		Action act = () =>
			OggOpusDecoder.Decode(data, CancellationToken.None);

		act.Should().Throw<NotSupportedException>();
	}
}

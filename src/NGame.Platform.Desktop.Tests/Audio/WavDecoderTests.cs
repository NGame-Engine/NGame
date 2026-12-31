using System.Buffers.Binary;
using AwesomeAssertions;
using NGame.Platform.Desktop.Audio;

namespace NGame.Platform.Desktop.Tests.Audio;



public class WavDecoderTests
{
	[Fact]
	public void Decode_ReadsMono16BitPcm()
	{
		byte[] samples = [1, 2, 3, 4];
		var data = BuildWav(
			channels: 1,
			sampleRate: 44100,
			bitsPerSample: 16,
			samples
		);

		var pcm = WavDecoder.Decode(data);

		pcm.Channels.Should().Be(1);
		pcm.SampleRate.Should().Be(44100);
		pcm.BitsPerSample.Should().Be(16);
		pcm.Samples.Should().Equal(samples);
	}


	[Fact]
	public void Decode_SkipsOtherAndPaddingChunks()
	{
		byte[] samples = [7, 8, 9, 10];
		var data = BuildWav(
			channels: 2,
			sampleRate: 22050,
			bitsPerSample: 8,
			samples,
			extraChunk: [(byte)'J', (byte)'U', (byte)'N', (byte)'K', 1, 0, 0, 0, 99, 0]
		);

		var pcm = WavDecoder.Decode(data);

		pcm.Channels.Should().Be(2);
		pcm.SampleRate.Should().Be(22050);
		pcm.BitsPerSample.Should().Be(8);
		pcm.Samples.Should().Equal(samples);
	}


	[Fact]
	public void Decode_NotRiff_Throws()
	{
		Action act = () => WavDecoder.Decode("not a wave file"u8.ToArray());

		act.Should().Throw<InvalidDataException>();
	}


	[Fact]
	public void Decode_UnsupportedEncoding_Throws()
	{
		var data = BuildWav(
			channels: 1,
			sampleRate: 44100,
			bitsPerSample: 16,
			[1, 2, 3, 4],
			audioFormat: 3
		);

		Action act = () => WavDecoder.Decode(data);

		act.Should().Throw<NotSupportedException>();
	}


	[Fact]
	public void Decode_TruncatedDataChunk_Throws()
	{
		var data = BuildWav(
			channels: 1,
			sampleRate: 44100,
			bitsPerSample: 16,
			[1, 2, 3, 4]
		);
		var truncated = data[..^2];

		Action act = () => WavDecoder.Decode(truncated);

		act.Should().Throw<InvalidDataException>();
	}


	private static byte[] BuildWav(
		ushort channels,
		int sampleRate,
		ushort bitsPerSample,
		byte[] samples,
		ushort audioFormat = 1,
		byte[]? extraChunk = null
	)
	{
		using var stream = new MemoryStream();
		using var writer = new BinaryWriter(stream);

		writer.Write("RIFF"u8);
		writer.Write(0u);
		writer.Write("WAVE"u8);

		writer.Write("fmt "u8);
		writer.Write(16u);
		writer.Write(audioFormat);
		writer.Write(channels);
		writer.Write((uint)sampleRate);
		writer.Write((uint)(sampleRate * channels * (bitsPerSample / 8)));
		writer.Write((ushort)(channels * (bitsPerSample / 8)));
		writer.Write(bitsPerSample);

		if (extraChunk != null)
		{
			writer.Write(extraChunk);
		}

		writer.Write("data"u8);
		writer.Write((uint)samples.Length);
		writer.Write(samples);

		var bytes = stream.ToArray();
		BinaryPrimitives.WriteUInt32LittleEndian(
			bytes.AsSpan(4, 4),
			(uint)(bytes.Length - 8)
		);
		return bytes;
	}
}

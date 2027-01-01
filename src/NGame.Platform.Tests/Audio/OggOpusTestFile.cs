using System.Buffers.Binary;
using System.Text;
using Concentus;
using Concentus.Enums;

namespace NGame.Platform.Tests.Audio;



internal static class OggOpusTestFile
{
	private const int SampleRate = 48000;
	private const int FrameSamples = 960;
	private const int Serial = 0x12345678;


	public static byte[] Encode(
		int channels = 1,
		int frames = 9600,
		int preSkip = 0,
		int? endTrimFrames = null
	)
	{
		var pcm = CreateSine(channels, frames);
		var encoder = OpusCodecFactory.CreateEncoder(
			SampleRate,
			channels,
			OpusApplication.OPUS_APPLICATION_AUDIO
		);

		var packets = new List<byte[]>();
		var packetBuffer = new byte[1275];
		for (var offset = 0; offset < frames; offset += FrameSamples)
		{
			var count = Math.Min(FrameSamples, frames - offset);
			var input = new short[FrameSamples * channels];
			pcm
				.AsSpan(offset * channels, count * channels)
				.CopyTo(input);
			var length = encoder.Encode(
				input,
				FrameSamples,
				packetBuffer,
				packetBuffer.Length
			);
			packets.Add(packetBuffer.AsSpan(0, length).ToArray());
		}

		using var stream = new MemoryStream();
		WritePage(stream, 0x02, 0, 0, BuildOpusHead(channels, preSkip));
		WritePage(stream, 0x00, 0, 1, BuildOpusTags());

		var cumulativeFrames = 0;
		var sequence = 2u;
		for (var i = 0; i < packets.Count; i++)
		{
			cumulativeFrames += FrameSamples;
			var isLast = i == packets.Count - 1;
			var granule = preSkip + cumulativeFrames;
			if (isLast && endTrimFrames is { } trim)
			{
				granule -= trim;
			}

			WritePage(
				stream,
				(byte)(isLast ? 0x04 : 0x00),
				granule,
				sequence++,
				packets[i]
			);
		}

		return stream.ToArray();
	}


	public static byte[] BuildHeaderOnly(byte channels, byte mappingFamily)
	{
		using var stream = new MemoryStream();
		WritePage(
			stream,
			0x02,
			0,
			0,
			BuildOpusHead(channels, 0, mappingFamily)
		);
		WritePage(stream, 0x04, 0, 1, BuildOpusTags());
		return stream.ToArray();
	}


	private static short[] CreateSine(int channels, int frames)
	{
		var pcm = new short[frames * channels];
		for (var i = 0; i < frames; i++)
		{
			var value = (short)(
				Math.Sin(i * 2 * Math.PI * 440 / SampleRate) * 8000
			);
			for (var channel = 0; channel < channels; channel++)
			{
				pcm[i * channels + channel] = value;
			}
		}

		return pcm;
	}


	private static byte[] BuildOpusHead(
		int channels,
		int preSkip,
		byte mappingFamily = 0
	)
	{
		using var stream = new MemoryStream();
		using var writer = new BinaryWriter(stream, Encoding.ASCII, true);
		writer.Write("OpusHead"u8);
		writer.Write((byte)1);
		writer.Write((byte)channels);
		writer.Write((ushort)preSkip);
		writer.Write((uint)SampleRate);
		writer.Write((short)0);
		writer.Write(mappingFamily);
		return stream.ToArray();
	}


	private static byte[] BuildOpusTags()
	{
		using var stream = new MemoryStream();
		using var writer = new BinaryWriter(stream, Encoding.ASCII, true);
		writer.Write("OpusTags"u8);
		writer.Write(4u);
		writer.Write("test"u8);
		writer.Write(0u);
		return stream.ToArray();
	}


	private static void WritePage(
		Stream stream,
		byte headerType,
		long granulePosition,
		uint sequence,
		params byte[][] packets
	)
	{
		var lacingValues = new List<byte>();
		using var payload = new MemoryStream();

		foreach (var packet in packets)
		{
			var offset = 0;
			while (packet.Length - offset >= 255)
			{
				lacingValues.Add(255);
				payload.Write(packet, offset, 255);
				offset += 255;
			}

			var remaining = packet.Length - offset;
			lacingValues.Add((byte)remaining);
			payload.Write(packet, offset, remaining);
		}

		var header = new byte[27];
		"OggS"u8.CopyTo(header);
		header[4] = 0;
		header[5] = headerType;
		BinaryPrimitives.WriteInt64LittleEndian(header.AsSpan(6, 8), granulePosition);
		BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(14, 4), Serial);
		BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(18, 4), sequence);
		BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(22, 4), 0);
		header[26] = (byte)lacingValues.Count;

		stream.Write(header);
		stream.Write(lacingValues.ToArray());
		stream.Write(payload.GetBuffer(), 0, (int)payload.Length);
	}
}

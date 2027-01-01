using System.Buffers.Binary;
using Concentus;

namespace NGame.Platform.Audio;



internal static class OggOpusDecoder
{
	private const int OpusSampleRate = 48000;
	private const int MaxPacketSamples = 5760;
	private const int PageHeaderSize = 27;


	public static DecodedAudioClip Decode(
		ReadOnlyMemory<byte> data,
		CancellationToken cancellationToken
	)
	{
		var bytes = data.Span;
		var offset = 0;
		var streamSerial = 0;
		var packetIndex = 0;
		var channels = 0;
		var preSkip = 0;
		var lastGranule = -1L;
		var eos = false;
		IOpusDecoder? decoder = null;
		short[]? decodeBuffer = null;

		using var packet = new MemoryStream(1024);
		var pcm = new ShortBuffer();

		while (offset < bytes.Length && !eos)
		{
			cancellationToken.ThrowIfCancellationRequested();

			if (offset + PageHeaderSize > bytes.Length)
			{
				throw new InvalidDataException("Truncated Ogg page header.");
			}

			var header = bytes.Slice(offset, PageHeaderSize);
			if (!header[..4].SequenceEqual("OggS"u8))
			{
				throw new InvalidDataException("File is not an Ogg stream.");
			}

			if (header[4] != 0)
			{
				throw new InvalidDataException(
					$"Unsupported Ogg stream structure version {header[4]}."
				);
			}

			var headerType = header[5];
			var granulePosition = BinaryPrimitives.ReadInt64LittleEndian(header[6..]);
			var serial = BinaryPrimitives.ReadInt32LittleEndian(header[14..]);
			var segmentCount = header[26];
			var segmentTableOffset = offset + PageHeaderSize;

			if (segmentTableOffset + segmentCount > bytes.Length)
			{
				throw new InvalidDataException("Truncated Ogg segment table.");
			}

			var segmentTable = bytes.Slice(segmentTableOffset, segmentCount);
			var payloadOffset = segmentTableOffset + segmentCount;
			var payloadLength = 0;
			foreach (var lacing in segmentTable)
			{
				payloadLength += lacing;
			}

			if (payloadOffset + payloadLength > bytes.Length)
			{
				throw new InvalidDataException("Truncated Ogg page payload.");
			}

			var pageEnd = payloadOffset + payloadLength;

			if (offset == 0)
			{
				if ((headerType & 0x02) == 0)
				{
					throw new InvalidDataException(
						"First Ogg page is not a beginning-of-stream page."
					);
				}

				streamSerial = serial;
			}
			else if (serial != streamSerial)
			{
				offset = pageEnd;
				continue;
			}

			var isContinuation = (headerType & 0x01) != 0;
			if (isContinuation != (packet.Length > 0))
			{
				throw new InvalidDataException(
					"Ogg packet continuation flag does not match page contents."
				);
			}

			var dataOffset = payloadOffset;
			foreach (var lacing in segmentTable)
			{
				if (lacing > 0)
				{
					packet.Write(bytes.Slice(dataOffset, lacing));
				}

				dataOffset += lacing;
				if (lacing == 255) continue;

				var packetData = packet.GetBuffer().AsSpan(0, (int)packet.Length);

				if (packetIndex == 0)
				{
					ParseOpusHead(packetData, out channels, out preSkip);
					decoder = OpusCodecFactory.CreateDecoder(
						OpusSampleRate,
						channels
					);
					decodeBuffer = new short[MaxPacketSamples * channels];
				}
				else if (packetIndex == 1)
				{
					if (!packetData.StartsWith("OpusTags"u8))
					{
						throw new InvalidDataException(
							"Second Ogg Opus packet is not an OpusTags header."
						);
					}
				}
				else
				{
					int decodedSamples;
					try
					{
						decodedSamples = decoder!.Decode(
							packetData,
							decodeBuffer!,
							MaxPacketSamples
						);
					}
					catch (OpusException exception)
					{
						throw new InvalidDataException(
							"Could not decode Ogg Opus packet.",
							exception
						);
					}

					if (decodedSamples <= 0)
					{
						throw new InvalidDataException(
							"Ogg Opus packet decoded to no samples."
						);
					}

					pcm.Append(decodeBuffer!.AsSpan(0, decodedSamples * channels));
				}

				packetIndex++;
				packet.SetLength(0);
			}

			if (granulePosition >= 0)
			{
				lastGranule = granulePosition;
			}

			if ((headerType & 0x04) != 0)
			{
				eos = true;
			}

			offset = pageEnd;
		}

		if (packetIndex < 3 || decoder == null)
		{
			throw new InvalidDataException(
				"Ogg Opus stream does not contain any audio packets."
			);
		}

		if (packet.Length > 0)
		{
			throw new InvalidDataException(
				"Ogg Opus stream ends in the middle of a packet."
			);
		}

		var totalFrames = pcm.Length / channels;
		var startFrame = Math.Min(preSkip, totalFrames);
		var endFrame = lastGranule > 0
			? (int)Math.Min(totalFrames, lastGranule)
			: totalFrames;
		if (endFrame < startFrame)
		{
			endFrame = startFrame;
		}

		var samples = pcm.Slice(
			startFrame * channels,
			(endFrame - startFrame) * channels
		);

		return new DecodedAudioClip(samples, channels, OpusSampleRate);
	}


	private static void ParseOpusHead(
		ReadOnlySpan<byte> packet,
		out int channels,
		out int preSkip
	)
	{
		if (packet.Length < 19 || !packet.StartsWith("OpusHead"u8))
		{
			throw new InvalidDataException(
				"First Ogg Opus packet is not an OpusHead header."
			);
		}

		if ((packet[8] >> 4) != 0)
		{
			throw new NotSupportedException(
				$"Unsupported Ogg Opus version {packet[8]}."
			);
		}

		channels = packet[9];
		preSkip = BinaryPrimitives.ReadUInt16LittleEndian(packet[10..]);
		var mappingFamily = packet[18];

		if (channels is not (1 or 2))
		{
			throw new NotSupportedException(
				$"Only mono and stereo Ogg Opus files are supported, found {channels} channels."
			);
		}

		if (mappingFamily != 0)
		{
			throw new NotSupportedException(
				$"Only Opus channel mapping family 0 is supported, found {mappingFamily}."
			);
		}
	}



	private sealed class ShortBuffer
	{
		private short[] _buffer = new short[4096];


		public int Length { get; private set; }


		public void Append(ReadOnlySpan<short> samples)
		{
			EnsureCapacity(Length + samples.Length);
			samples.CopyTo(_buffer.AsSpan(Length));
			Length += samples.Length;
		}


		public short[] Slice(int start, int length)
		{
			var result = new short[length];
			_buffer.AsSpan(start, length).CopyTo(result);
			return result;
		}


		private void EnsureCapacity(int required)
		{
			if (required <= _buffer.Length) return;

			var newSize = Math.Max(required, _buffer.Length * 2);
			Array.Resize(ref _buffer, newSize);
		}
	}
}

using System.Buffers.Binary;

namespace NGame.Platform.Desktop.Audio;



internal readonly record struct WavPcm(
	byte[] Samples,
	int Channels,
	int BitsPerSample,
	int SampleRate
);



internal static class WavDecoder
{
	public static WavPcm Decode(byte[] data)
	{
		if (
			data.Length < 12 ||
			!data.AsSpan(0, 4).SequenceEqual("RIFF"u8) ||
			!data.AsSpan(8, 4).SequenceEqual("WAVE"u8)
		)
		{
			throw new InvalidDataException("File is not a RIFF WAVE file.");
		}

		var formatFound = false;
		var audioFormat = 0;
		var channels = 0;
		var sampleRate = 0;
		var bitsPerSample = 0;
		var dataOffset = -1;
		var dataLength = 0;

		var offset = 12;
		while (offset + 8 <= data.Length)
		{
			var chunkId = data.AsSpan(offset, 4);
			var chunkSize = BinaryPrimitives.ReadUInt32LittleEndian(
				data.AsSpan(offset + 4, 4)
			);
			var payloadOffset = offset + 8;
			var remaining = data.Length - payloadOffset;

			if (chunkSize > (uint)remaining)
			{
				throw new InvalidDataException(
					"WAV chunk extends past the end of the file."
				);
			}

			var size = (int)chunkSize;

			if (chunkId.SequenceEqual("fmt "u8))
			{
				if (size < 16)
				{
					throw new InvalidDataException(
						"WAV fmt chunk is shorter than 16 bytes."
					);
				}

				var format = data.AsSpan(payloadOffset, size);
				audioFormat = BinaryPrimitives.ReadUInt16LittleEndian(format);
				channels = BinaryPrimitives.ReadUInt16LittleEndian(format[2..]);
				var rate = BinaryPrimitives.ReadUInt32LittleEndian(format[4..]);
				if (rate > int.MaxValue)
				{
					throw new InvalidDataException("WAV sample rate is too large.");
				}

				sampleRate = (int)rate;
				bitsPerSample = BinaryPrimitives.ReadUInt16LittleEndian(format[14..]);
				formatFound = true;
			}
			else if (chunkId.SequenceEqual("data"u8))
			{
				dataOffset = payloadOffset;
				dataLength = size;
				break;
			}

			var nextOffset =
				(long)payloadOffset + size + (size & 1);
			if (nextOffset >= data.Length)
			{
				break;
			}

			offset = (int)nextOffset;
		}

		if (!formatFound)
		{
			throw new InvalidDataException("WAV file has no fmt chunk.");
		}

		if (dataOffset < 0)
		{
			throw new InvalidDataException("WAV file has no data chunk.");
		}

		if (audioFormat != 1)
		{
			throw new NotSupportedException(
				$"Only PCM WAV files are supported, found format {audioFormat}."
			);
		}

		if (channels is not (1 or 2))
		{
			throw new NotSupportedException(
				$"Only mono and stereo WAV files are supported, found {channels} channels."
			);
		}

		if (bitsPerSample is not (8 or 16))
		{
			throw new NotSupportedException(
				$"Only 8-bit and 16-bit WAV files are supported, found {bitsPerSample} bits."
			);
		}

		if (sampleRate <= 0)
		{
			throw new InvalidDataException("WAV sample rate must be positive.");
		}

		if (dataLength == 0)
		{
			throw new InvalidDataException("WAV file contains no audio data.");
		}

		var blockAlign = channels * (bitsPerSample / 8);
		if (dataLength % blockAlign != 0)
		{
			throw new InvalidDataException(
				"WAV data chunk size is not aligned to whole samples."
			);
		}

		var samples = data
			.AsSpan(dataOffset, dataLength)
			.ToArray();

		return new WavPcm(samples, channels, bitsPerSample, sampleRate);
	}
}

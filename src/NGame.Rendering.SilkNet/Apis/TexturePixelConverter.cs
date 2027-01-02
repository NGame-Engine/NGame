namespace NGame.Rendering.SilkNet.Apis;



internal static class TexturePixelConverter
{
	public static byte[] ToRgba(
		ReadOnlySpan<byte> pixels,
		TextureFormat format,
		int pixelCount
	)
	{
		if (format == TextureFormat.Rgba8)
		{
			if (pixels.Length != pixelCount * 4)
			{
				throw new ArgumentException(
					"Rgba8 texture data must contain four bytes per pixel.",
					nameof(pixels)
				);
			}

			return pixels.ToArray();
		}

		if (pixels.Length != pixelCount)
		{
			throw new ArgumentException(
				"Alpha8 texture data must contain one byte per pixel.",
				nameof(pixels)
			);
		}

		var rgba = new byte[pixelCount * 4];
		for (var index = 0; index < pixelCount; index++)
		{
			var offset = index * 4;
			rgba[offset] = byte.MaxValue;
			rgba[offset + 1] = byte.MaxValue;
			rgba[offset + 2] = byte.MaxValue;
			rgba[offset + 3] = pixels[index];
		}

		return rgba;
	}
}

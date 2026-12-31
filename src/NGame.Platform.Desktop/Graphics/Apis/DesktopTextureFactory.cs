using NGame.Engine;
using NGame.Rendering;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal sealed class DesktopTextureFactory(
		TextureRegistry textureRegistry,
		LowLevelCalls lowLevelCalls
) : ITextureFactory
{
	public ITexture2D CreateTexture(
			int width,
			int height,
			TextureFormat format,
			ReadOnlySpan<byte> pixels,
			SamplerFilter minFilter,
			SamplerFilter magFilter,
			WrapMode wrapModeU,
			WrapMode wrapModeV,
			bool generateMipmaps
	)
	{
		if (width <= 0 || height <= 0)
		{
			throw new ArgumentOutOfRangeException(
					nameof(width),
					"Texture dimensions must be positive."
			);
		}

		var builder = textureRegistry
				.CreateTexture()
				.WithSize(width, height)
				.WithMinFilter(minFilter)
				.WithMaxFilter(magFilter)
				.WithWrapModeS(wrapModeU)
				.WithWrapModeT(wrapModeV);

		if (!pixels.IsEmpty)
		{
			var rgba = ToRgba(pixels, format, width * height);
			builder.WithData(rgba.ToArray());
		}

		if (generateMipmaps) builder.WithMipmaps();

		return new DesktopTexture2D(builder.Build(), format, textureRegistry);
	}


	public void UpdateTexture(
			ITexture2D texture,
			int x,
			int y,
			int width,
			int height,
			ReadOnlySpan<byte> pixels
	)
	{
		if (texture is not DesktopTexture2D desktopTexture)
		{
			throw new ArgumentException(
					"Texture was not created by this platform.",
					nameof(texture)
			);
		}

		if (
				x < 0 ||
				y < 0 ||
				width <= 0 ||
				height <= 0 ||
				x + width > texture.Width ||
				y + height > texture.Height
		)
		{
			throw new ArgumentOutOfRangeException(
					nameof(width),
					"Updated region is outside the texture."
			);
		}

		var rgba = ToRgba(pixels, texture.Format, width * height);
		lowLevelCalls.UpdateTextureData(
				desktopTexture.Key.Handle,
				x,
				y,
				(uint)width,
				(uint)height,
				rgba
		);
	}


	private static byte[] ToRgba(
			ReadOnlySpan<byte> pixels,
			TextureFormat format,
			int pixelCount
	)
	{
		if (format == TextureFormat.Rgba8)
		{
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

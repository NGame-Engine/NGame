using NGame.Rendering;

namespace NGame.Platform.Web.Rendering;



internal readonly record struct WebGlTextureKey(
	uint Handle,
	int Width,
	int Height,
	int Generation
);



internal sealed class WebGlTextureRegistry
{
	private readonly List<WebGlTextureKey> _textureKeys = [];

	public int Generation { get; private set; } = 1;


	public WebGlTextureKey Create(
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

		var rgba = pixels.IsEmpty
			? null
			: WebTexturePixelConverter.ToRgba(pixels, format, width * height);

		var handle = CreateNativeTexture(
			width,
			height,
			rgba,
			minFilter.ToWebGlFilter(),
			magFilter.ToWebGlFilter(),
			wrapModeU.ToWebGlWrapMode(),
			wrapModeV.ToWebGlWrapMode(),
			generateMipmaps
		);

		var key = new WebGlTextureKey(handle, width, height, Generation);
		_textureKeys.Add(key);
		return key;
	}


	public unsafe void Update(
		WebGlTextureKey key,
		int x,
		int y,
		int width,
		int height,
		byte[] pixels
	)
	{
		fixed (byte* pointer = pixels)
		{
			WebGlNative.ng_webgl_update_texture(
				key.Handle,
				x,
				y,
				width,
				height,
				pointer
			);
		}
	}


	public void Unload(WebGlTextureKey key)
	{
		if (key.Generation != Generation) return;
		if (!_textureKeys.Remove(key)) return;

		WebGlNative.ng_webgl_delete_texture(key.Handle);
	}


	public void UnloadAll()
	{
		var handles = _textureKeys
			.Where(key => key.Generation == Generation)
			.Select(key => key.Handle)
			.ToArray();

		_textureKeys.Clear();
		foreach (var handle in handles)
		{
			WebGlNative.ng_webgl_delete_texture(handle);
		}
	}


	public void Invalidate()
	{
		_textureKeys.Clear();
		Generation++;
	}


	public uint ResolveHandle(ITexture2D? texture)
	{
		var resolved = texture;
		while (resolved is ITexture2DProxy proxy)
		{
			resolved = proxy.InnerTexture;
		}

		if (resolved is not WebGlTexture2D glTexture)
		{
			throw new InvalidOperationException(
				"Texture was not created by this renderer."
			);
		}

		if (!ReferenceEquals(glTexture.Registry, this))
		{
			throw new InvalidOperationException(
				"Texture belongs to a different renderer."
			);
		}

		if (glTexture.IsDisposed)
		{
			throw new InvalidOperationException("Texture has been disposed.");
		}

		if (glTexture.Key.Generation != Generation)
		{
			throw new InvalidOperationException(
				"Texture belongs to a lost graphics context."
			);
		}

		return glTexture.Key.Handle;
	}


	private static unsafe uint CreateNativeTexture(
		int width,
		int height,
		byte[]? rgba,
		int minFilter,
		int magFilter,
		int wrapU,
		int wrapV,
		bool generateMipmaps
	)
	{
		fixed (byte* pointer = rgba)
		{
			return WebGlNative.ng_webgl_create_texture(
				width,
				height,
				pointer,
				minFilter,
				magFilter,
				wrapU,
				wrapV,
				generateMipmaps ? 1 : 0
			);
		}
	}
}



internal sealed class WebGlTexture2D(
	WebGlTextureKey key,
	TextureFormat format,
	WebGlTextureRegistry registry
) : ITexture2D
{
	private bool _disposed;

	internal WebGlTextureKey Key { get; } = key;
	internal WebGlTextureRegistry Registry { get; } = registry;
	public bool IsDisposed => _disposed;
	public int Width => Key.Width;
	public int Height => Key.Height;
	public TextureFormat Format { get; } = format;


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		Registry.Unload(Key);
	}
}



internal static class WebTexturePixelConverter
{
	public static byte[] ToRgba(
		ReadOnlySpan<byte> pixels,
		TextureFormat format,
		int pixelCount
	)
	{
		if (format == TextureFormat.Rgba8)
		{
			if (pixels.Length < pixelCount * 4)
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



internal static class WebTextureEnumMapper
{
	public static int ToWebGlFilter(this SamplerFilter filter) =>
		filter switch
		{
			SamplerFilter.Nearest => 0x2600,
			SamplerFilter.Linear => 0x2601,
			_ => throw new ArgumentOutOfRangeException(nameof(filter)),
		};


	public static int ToWebGlWrapMode(this WrapMode wrapMode) =>
		wrapMode switch
		{
			WrapMode.Repeat => 0x2901,
			WrapMode.ClampToBorder => 0x812D,
			WrapMode.ClampToEdge => 0x812F,
			WrapMode.MirroredRepeat => 0x8370,
			_ => throw new ArgumentOutOfRangeException(nameof(wrapMode)),
		};
}

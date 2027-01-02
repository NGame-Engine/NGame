namespace NGame.Rendering.SilkNet.Apis;



internal sealed class TextureRegistry(GlApi lowLevel)
{
	private readonly List<TextureKey> _textureKeys = [];
	private GlApi _lowLevel = lowLevel;

	public int Generation { get; private set; } = 1;


	public void Attach(GlApi lowLevel) => _lowLevel = lowLevel;


	public TextureKey Create(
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

		byte[]? rgba = pixels.IsEmpty
			? null
			: TexturePixelConverter.ToRgba(pixels, format, width * height);

		var handle = _lowLevel.CreateTexture(
			(uint)width,
			(uint)height,
			rgba,
			minFilter.ToSilkNetMin(),
			magFilter.ToSilkNetMag(),
			wrapModeU.ToSilkNet(),
			wrapModeV.ToSilkNet()
		);

		if (generateMipmaps) _lowLevel.GenerateMipmap();

		var key = new TextureKey(handle, (uint)width, (uint)height, Generation);
		_textureKeys.Add(key);
		return key;
	}


	public void Update(TextureKey key, int x, int y, uint width, uint height, byte[] pixels) =>
		_lowLevel.UpdateTextureData(key.Handle, x, y, width, height, pixels);


	public void Unload(TextureKey key)
	{
		if (key.Generation != Generation) return;
		if (!_textureKeys.Remove(key)) return;

		_lowLevel.DeleteTextures([key.Handle]);
	}


	public void UnloadAll()
	{
		var handles = _textureKeys
			.Where(key => key.Generation == Generation)
			.Select(key => key.Handle)
			.ToArray();

		_textureKeys.Clear();
		if (handles.Length > 0) _lowLevel.DeleteTextures(handles);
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

		if (resolved is not SilkNetTexture2D glTexture)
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
}

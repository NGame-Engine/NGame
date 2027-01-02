namespace NGame.Rendering;



/// <summary>
/// Wraps a platform texture factory for runtime-created textures. Keeps a CPU
/// copy of each texture's pixels so <see cref="Restore"/> can recreate them
/// after graphics context loss.
/// </summary>
public sealed class RetainingTextureFactory(
	ITextureFactory inner
) : ITextureFactory, IDisposable
{
	private readonly List<RetainedTexture> _textures = [];
	private bool _disposed;

	internal ITextureFactory Inner => inner;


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
		ThrowIfDisposed();

		var retainedPixels = pixels.IsEmpty ? null : pixels.ToArray();
		var current = inner.CreateTexture(
			width,
			height,
			format,
			pixels,
			minFilter,
			magFilter,
			wrapModeU,
			wrapModeV,
			generateMipmaps
		);

		var texture = new RetainedTexture(
			this,
			inner,
			width,
			height,
			format,
			minFilter,
			magFilter,
			wrapModeU,
			wrapModeV,
			generateMipmaps,
			current,
			retainedPixels
		);
		_textures.Add(texture);
		return texture;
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
		ThrowIfDisposed();
		if (texture is not RetainedTexture retained ||
			!ReferenceEquals(retained.Owner, this))
		{
			throw new ArgumentException(
				"Texture was not created by this factory.",
				nameof(texture)
			);
		}

		retained.Update(x, y, width, height, pixels);
	}


	public void Restore()
	{
		ThrowIfDisposed();

		foreach (var texture in _textures)
		{
			texture.Restore();
		}
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		foreach (var texture in _textures.ToArray())
		{
			texture.Dispose();
		}

		_textures.Clear();
	}


	private void ThrowIfDisposed()
	{
		if (_disposed) throw new ObjectDisposedException(nameof(RetainingTextureFactory));
	}


	internal void Remove(RetainedTexture texture) => _textures.Remove(texture);
}



internal sealed class RetainedTexture(
	RetainingTextureFactory owner,
	ITextureFactory inner,
	int width,
	int height,
	TextureFormat format,
	SamplerFilter minFilter,
	SamplerFilter magFilter,
	WrapMode wrapModeU,
	WrapMode wrapModeV,
	bool generateMipmaps,
	ITexture2D current,
	byte[]? pixels
) : ITexture2DProxy
{
	private ITexture2D _current = current;
	private byte[]? _pixels = pixels;
	private bool _disposed;

	internal RetainingTextureFactory Owner { get; } = owner;
	public int Width { get; } = width;
	public int Height { get; } = height;
	public TextureFormat Format { get; } = format;
	public ITexture2D InnerTexture => _current;


	public void Update(
		int x,
		int y,
		int updateWidth,
		int updateHeight,
		ReadOnlySpan<byte> updatePixels
	)
	{
		if (_disposed) throw new ObjectDisposedException(nameof(ITexture2D));

		if (
			x < 0 ||
			y < 0 ||
			updateWidth <= 0 ||
			updateHeight <= 0 ||
			x + updateWidth > Width ||
			y + updateHeight > Height
		)
		{
			throw new ArgumentOutOfRangeException(
				nameof(updateWidth),
				"Updated region is outside the texture."
			);
		}

		var bytesPerPixel = Format == TextureFormat.Rgba8 ? 4 : 1;
		var expectedLength = updateWidth * updateHeight * bytesPerPixel;
		if (updatePixels.Length < expectedLength)
		{
			throw new ArgumentException(
				$"Updated pixels do not match the texture format. " +
				$"Expected at least {expectedLength}, got {updatePixels.Length} " +
				$"for {updateWidth}x{updateHeight} {Format}.",
				nameof(updatePixels)
			);
		}

		_pixels ??= new byte[Width * Height * bytesPerPixel];
		var rowBytes = updateWidth * bytesPerPixel;
		for (var row = 0; row < updateHeight; row++)
		{
			var sourceOffset = row * rowBytes;
			var destinationOffset = ((y + row) * Width + x) * bytesPerPixel;
			updatePixels
				.Slice(sourceOffset, rowBytes)
				.CopyTo(_pixels.AsSpan(destinationOffset, rowBytes));
		}

		inner.UpdateTexture(
			_current,
			x,
			y,
			updateWidth,
			updateHeight,
			updatePixels
		);
	}


	public void Restore()
	{
		var restoredPixels = _pixels is null
			? ReadOnlySpan<byte>.Empty
			: _pixels.AsSpan();

		_current = inner.CreateTexture(
			Width,
			Height,
			Format,
			restoredPixels,
			minFilter,
			magFilter,
			wrapModeU,
			wrapModeV,
			generateMipmaps
		);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		_current.Dispose();
		Owner.Remove(this);
	}
}

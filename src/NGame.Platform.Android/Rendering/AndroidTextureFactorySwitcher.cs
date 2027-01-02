using NGame.Rendering;

namespace NGame.Platform.Android.Rendering;



internal sealed class AndroidTextureFactorySwitcher : ITextureFactory
{
	private ITextureFactory? _inner;


	public void Attach(ITextureFactory inner) => _inner = inner;


	public void Detach() => _inner = null;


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
		if (_inner is not null)
		{
			return _inner.CreateTexture(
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
		}

		return new PlaceholderTexture(width, height, format);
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
		if (_inner is null) return;
		if (texture is PlaceholderTexture) return;

		_inner.UpdateTexture(texture, x, y, width, height, pixels);
	}



	private sealed class PlaceholderTexture(
		int width,
		int height,
		TextureFormat format
	) : ITexture2D
	{
		public int Width { get; } = width;
		public int Height { get; } = height;
		public TextureFormat Format { get; } = format;

		public void Dispose() { }
	}
}

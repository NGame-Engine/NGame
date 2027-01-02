namespace NGame.Rendering.SilkNet.Apis;



internal sealed class SilkNetTexture2D(
	TextureKey key,
	TextureFormat format,
	TextureRegistry registry
) : ITexture2D
{
	private bool _disposed;

	internal TextureKey Key { get; } = key;
	internal TextureRegistry Registry { get; } = registry;
	public bool IsDisposed => _disposed;
	public int Width => (int)Key.Width;
	public int Height => (int)Key.Height;
	public TextureFormat Format { get; } = format;


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		Registry.Unload(Key);
	}
}

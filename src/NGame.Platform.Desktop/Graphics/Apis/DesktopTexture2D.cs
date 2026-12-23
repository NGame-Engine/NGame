using NGame.Rendering;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal sealed class DesktopTexture2D(
		TextureKey key,
		TextureFormat format,
		TextureRegistry registry
) : ITexture2D
{
	private bool _disposed;


	internal TextureKey Key { get; } = key;
	public int Width => (int)Key.Width;
	public int Height => (int)Key.Height;
	public TextureFormat Format { get; } = format;


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		registry.UnloadTexture(Key);
	}
}

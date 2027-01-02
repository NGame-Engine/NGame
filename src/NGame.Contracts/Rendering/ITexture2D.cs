namespace NGame.Rendering;



/// <summary>
/// An opaque platform texture. Dispose it to release its platform resource.
/// </summary>
public interface ITexture2D : IDisposable
{
	int Width { get; }
	int Height { get; }
	TextureFormat Format { get; }
}

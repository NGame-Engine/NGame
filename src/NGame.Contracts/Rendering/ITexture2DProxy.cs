namespace NGame.Rendering;



/// <summary>
/// A texture handle that forwards to an underlying texture. Renderers resolve
/// the proxy before using the texture so a wrapper can replace its inner
/// texture after context loss.
/// </summary>
public interface ITexture2DProxy : ITexture2D
{
	/// <summary>The texture currently backing this proxy.</summary>
	ITexture2D InnerTexture { get; }
}

using NGame.Engine;

namespace NGame.Rendering;



/// <summary>
/// Creates and updates platform textures without exposing the platform's
/// graphics API. Registered by the platform.
/// </summary>
public interface ITextureFactory
{
	/// <summary>
	/// Creates a texture with the given dimensions and optional initial pixel
	/// data. Pass an empty span to allocate without uploading pixels.
	/// </summary>
	ITexture2D CreateTexture(
			int width,
			int height,
			TextureFormat format,
			ReadOnlySpan<byte> pixels,
			SamplerFilter minFilter,
			SamplerFilter magFilter,
			WrapMode wrapModeU,
			WrapMode wrapModeV,
			bool generateMipmaps
	);


	/// <summary>
	/// Replaces a rectangular region of a texture with new pixel data in the
	/// texture's format.
	/// </summary>
	void UpdateTexture(
			ITexture2D texture,
			int x,
			int y,
			int width,
			int height,
			ReadOnlySpan<byte> pixels
	);
}

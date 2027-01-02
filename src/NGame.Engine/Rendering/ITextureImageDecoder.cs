namespace NGame.Rendering;



/// <summary>
/// Decodes encoded texture data into RGBA8 pixels for a platform texture
/// factory. Each platform supplies its own decoder.
/// </summary>
public interface ITextureImageDecoder
{
	DecodedTextureImage Decode(ReadOnlySpan<byte> encodedData);
}

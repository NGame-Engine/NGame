namespace NGame.Rendering;



/// <summary>
/// Decoded RGBA8 pixels ready for an <see cref="ITextureFactory"/>.
/// </summary>
public readonly record struct DecodedTextureImage(
	int Width,
	int Height,
	byte[] RgbaPixels
);

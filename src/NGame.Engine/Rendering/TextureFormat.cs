namespace NGame.Rendering;



/// <summary>
/// The pixel layout of a texture uploaded through <see cref="ITextureFactory"/>.
/// </summary>
public enum TextureFormat
{
	/// <summary>Four bytes per pixel: red, green, blue, alpha.</summary>
	Rgba8,

	/// <summary>One byte per pixel: alpha coverage.</summary>
	Alpha8,
}
